using ExtractorMaui.Functions.Data;
using ExtractorMaui.Models.List;
using System.Globalization;
using System.Text.Json;

namespace ExtractorMaui.Functions.Execute
{
    internal class CopyFiles
    {
        string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private readonly LogsFunctions _logs = new();

        public void CopyArchive(string destinationRute, string originRute, string NewOriginalName, string MFN)
        {
            try
            {
                File.Copy(originRute, destinationRute, true);
                _logs.SaveJson(NewOriginalName + " copiado correctamente", "MOVE", "SUCCESS");
            }
            catch (Exception ex)
            {
                string mensaje = $"Error con el archivo {NewOriginalName} : {ex.Message}";
                _logs.SaveJson(mensaje, "MOVE", "ERROR");
            }

        }
        public async void CopyFileAutomate(string sender)
        {
            //Conseguimos la ruta del archivo Json
            string jsonFilePath = Path.Combine(currentDirectory, "Resources", "Json", "moveFiles.json");
            string jsonData = File.ReadAllText(jsonFilePath);
            DateTime currentTime = DateTime.Now;
            MoveFiles moveFilesData = JsonSerializer.Deserialize<MoveFiles>(jsonData);

            string CheckjsonFilePath = Path.Combine(currentDirectory, "Resources", "Json", "checkList.json");
            string CheckjsonData = File.ReadAllText(CheckjsonFilePath);
            CheckLists checkFilesData = JsonSerializer.Deserialize<CheckLists>(CheckjsonData);

            if (moveFilesData != null && moveFilesData.moveFiles != null)
            {
                foreach (var moveFile in moveFilesData.moveFiles)
                {
                    if (moveFile.Status == true)
                    {
                        var currentCheckFile = checkFilesData.checkLists.
                                               Where(x => x.JsonName == moveFile.MoveFileName).
                                               Where(y => y.ExecutionDay == moveFile.DayOfWeek).
                                               Where(z => z.ScheduleType == moveFile.ScheduleType).
                                               Where(w => w.DayOfMonth == moveFile.DayOfMonth).
                                               FirstOrDefault();

                        if (currentCheckFile.LastExecution.Date >= DateTime.Now.Date)
                        {
                            continue;
                        }
                        string OriginalName = moveFile.MoveFileName;
                        string ModifiedName = OriginalName;
                        string Day = moveFile.DayOfWeek.Trim();
                        string Dmonth = moveFile.DayOfMonth.Trim();
                        string SchedTipe = moveFile.ScheduleType.Trim();
                        string ExTimer = moveFile.ExecutionTime;
                        DateTime ExTime = DateTime.Parse(ExTimer);
                        DateTime Lastmodified = new DateTime();
                        var trueFile = "";
                        //Lo defino como array debido a que puede encontrar más de un archivo, pero solo me interesa uno
                        if (Directory.Exists(moveFile.OriginalPath) && Directory.Exists(moveFile.DestinyPath))
                        {
                            string[] files = Directory.GetFiles(moveFile.OriginalPath, ModifiedName + "*");
                            //Si el archivo existe, files.Length debería arrojar un valor mayor a 0
                            if (files.Length > 0)
                            {
                                if (files.Length >= 2)
                                {
                                    DateTime compareModify;
                                    foreach (var fil in files)
                                    {
                                        if (Lastmodified == DateTime.MinValue)
                                        {
                                            Lastmodified = File.GetLastWriteTime(fil);
                                            trueFile = fil;
                                        }
                                        else
                                        {
                                            compareModify = File.GetLastWriteTime(fil);
                                            if (compareModify > Lastmodified)
                                            {
                                                Lastmodified = compareModify;
                                                trueFile = fil;
                                            }
                                        }
                                    }
                                    files[0] = trueFile;
                                }
                                string[] file = files[0].Split("\\");
                                int c = file.Length;
                                string name = file[c - 1];
                                string date = DateTime.Now.ToString("yyyyMMdd");
                                //Tomamos el primer archivo encontrado
                                string originRute = files[0];
                                string destinationRute = Path.Combine(moveFile.DestinyPath, name);
                                //Verificamos la hora
                                string currentDay = new CultureInfo("es-MX").TextInfo.ToTitleCase(
                                    currentTime.ToString("dddd", new CultureInfo("es-MX"))
                                );
                                //Verificar si la hora programada está dentro del rango
                                if (sender == "Button")
                                {
                                    string MFN = moveFile.MoveFileName;
                                    CopyArchive(destinationRute, originRute, name, MFN);
                                    return;
                                }
                                if (ExTime <= currentTime && ExTime.AddSeconds(120) > currentTime && sender == "Timer")
                                {
                                    string MFN = moveFile.MoveFileName;
                                    switch (SchedTipe)
                                    {
                                        case "Diario":
                                            CopyArchive(destinationRute, originRute, name, MFN);
                                            currentCheckFile.LastExecution = DateTime.Now;
                                            var optionsDiario = new JsonSerializerOptions { WriteIndented = true };
                                            string updatedJsonDiario = JsonSerializer.Serialize(checkFilesData, optionsDiario);
                                            File.WriteAllText(CheckjsonFilePath, updatedJsonDiario);
                                            break;

                                        case "Semanal":
                                            while (Day == currentDay)
                                            {
                                                CopyArchive(destinationRute, originRute, name, MFN);
                                                currentCheckFile.LastExecution = DateTime.Now;
                                                var optionsSemanal = new JsonSerializerOptions { WriteIndented = true };
                                                string updatedJsonSemanal = JsonSerializer.Serialize(checkFilesData, optionsSemanal);
                                                File.WriteAllText(CheckjsonFilePath, updatedJsonSemanal);
                                                break;
                                            }
                                            break;

                                        case "Mensual":
                                            int savedDay = int.Parse(Dmonth);
                                            bool isSameDay = currentTime.Day == savedDay && currentTime.Month == DateTime.Today.Month;
                                            while (isSameDay == true)
                                            {
                                                CopyArchive(destinationRute, originRute, name, MFN);
                                                currentCheckFile.LastExecution = DateTime.Now;
                                                var optionsMensual = new JsonSerializerOptions { WriteIndented = true };
                                                string updatedJsonMensual = JsonSerializer.Serialize(checkFilesData, optionsMensual);
                                                File.WriteAllText(CheckjsonFilePath, updatedJsonMensual);
                                                break;
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
