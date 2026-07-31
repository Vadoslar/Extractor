using ExtractorMaui.Functions.Data;
using Smartsheet.Api;

namespace ExtractorMaui.Functions.Execute
{
    partial class SmartsheetFunctions
    {
        private static readonly string accessToken = "w4QFCrKYsZ0usmW7vxpeaXFpcS5ac6lGynFoZ";
        private const int batchSize = 100;
        private static readonly Dictionary<long, string> ids = new()
                    {
                        { 8997409484918660 , "CarteraSemAnterior ADLA"},
                        { 356171877666692 , "CarteraSemAnterior GIVSA"}
                    };

        private static readonly LogsFunctions _logs = new();
        
        public void SmartsheetIDS()
        {
            SmartsheetClient smartsheet = new SmartsheetBuilder().SetAccessToken(accessToken).Build();
            try
            {
                foreach (var id in ids)
                {
                    try
                    {
                        List<long> rowIds = ObtenerTodosLosRowIds(smartsheet, id.Key);
                        EliminarFilas(smartsheet, id.Key, rowIds);
                        _logs.SaveJson("Filas limpiadas del archivo " + id.Value, "SMARTSHEET", "SUCCESS");
                    }
                    catch (Exception ex) 
                    {
                        _logs.SaveJson("No se pudieron limpiar las filas del archivo " + id.Value + " :" + ex.Message, "SMARTSHEET", "ERROR");
                    }
                }
            }
            catch (Exception ex)
            {
                _logs.SaveJson("Error al conectar con la API de Smartsheet :" + ex.Message, "SMARTSHEET", "ERROR");
            }
        }
        private static List<long> ObtenerTodosLosRowIds(SmartsheetClient smartsheet, long sheetId)
        {
            var rowIds = new List<long>();
            var sheet = smartsheet.SheetResources.GetSheet(sheetId, null, null, null, null, null, null, null);
            foreach (var row in sheet.Rows)
            {
                if (row.Id.HasValue)
                {
                    rowIds.Add(row.Id.Value);
                }
            }
            return rowIds;
        }
        private static void EliminarFilas(SmartsheetClient smartsheet, long sheetId, List<long> rowIds)
        {
            for (int i = 0; i < rowIds.Count; i += batchSize)
            {
                var batch = rowIds.GetRange(i, Math.Min(batchSize, rowIds.Count - i));
                smartsheet.SheetResources.RowResources.DeleteRows(sheetId, batch, true);
            }
        }
    }
}
