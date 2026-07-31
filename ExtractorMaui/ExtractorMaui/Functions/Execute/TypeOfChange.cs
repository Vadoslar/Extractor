
using System.Linq;

namespace ExtractorMaui.Functions.Execute
{
    internal class TypeOfChange
    {
        public async Task<string> ObtainTC()
        {
            string url = "https://dof.gob.mx/indicadores_detalle.php";
            string cod_tipo_indicador = "158";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

                // Usamos la fecha actual del sistema menos un día
                DateTime selectedDate = DateTime.Today;

                while (true)
                {
                    // Formatear las fechas para dfecha y hfecha
                    string dfecha = selectedDate.ToString("dd/MM/yyyy");
                    string hfecha = selectedDate.ToString("dd/MM/yyyy");

                    string fullUrl = $"{url}?cod_tipo_indicador={cod_tipo_indicador}&dfecha={Uri.EscapeDataString(dfecha)}&hfecha={Uri.EscapeDataString(hfecha)}";

                    try
                    {
                        HttpResponseMessage response = await client.GetAsync(fullUrl);
                        response.EnsureSuccessStatusCode();
                        string responseData = await response.Content.ReadAsStringAsync();

                        string filteredHtml = ExtractRelevantSection(responseData);
                        var (fecha, valor) = ExtractValue(filteredHtml);

                        if (fecha != "No se encontró la fecha." && valor != "No se encontró el valor.")
                        {
                            string original = valor;
                            double number = Math.Round(Convert.ToDouble(original), 5); // Redondea a 5 decimales
                            string formatted = number.ToString("F5");
                            return formatted; // Retorna el valor extraído
                        }
                        else
                        {
                            // Restar un día a la fecha seleccionada si no se encuentra un valor
                            selectedDate = selectedDate.AddDays(-1);
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        return null; // Retorna null en caso de error de red
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null; // Retorna null en caso de error inesperado
                    }
                }
            }
        }
        static string ExtractRelevantSection(string html)
        {
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);

            var tableNode = doc.DocumentNode.SelectSingleNode("//table[contains(@class, 'Tabla_borde')]");

            return tableNode != null ? tableNode.InnerHtml.Trim() : "No se encontró la sección deseada en el HTML.";
        }
        static (string, string) ExtractValue(string html)
        {
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);

            var fechaNode = doc.DocumentNode.SelectSingleNode("//td[@width='48%' and @align='center' and contains(@class, 'txt')]");
            var valorNode = doc.DocumentNode.SelectSingleNode("//td[@width='52%' and @align='center' and contains(@class, 'txt')]");

            string fecha = fechaNode?.InnerText.Trim() ?? "No se encontró la fecha.";
            string valor = valorNode?.InnerText.Trim() ?? "No se encontró el valor.";

            return (fecha, valor);
        }
    }
}
