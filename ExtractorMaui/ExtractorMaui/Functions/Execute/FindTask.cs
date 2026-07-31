using ExtractorMaui.Functions.Data;
using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Diagnostics;


namespace ExtractorMaui.Functions.Execute
{
    internal class FindTask
    {
        string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private TypeOfChange change = new TypeOfChange();
        private DataValidations validations = new DataValidations();
        private LogsFunctions _logs = new();
        public void FindTaskManual(VbsFiles? vbsFiles, VbsFile? file, string? validate)
        {
            string jsonFilePath = Path.Combine(currentDirectory, "Resources", "Json", "vbsFiles.json");
            string vbsFilePath = Path.Combine(currentDirectory, "Resources", "VBS");
            string csvOutputPath = "200.0.1.19\\cxc";
            string LastFileCreated;
            if (File.Exists(jsonFilePath))
            {
                if (vbsFiles == null)
                {
                    {
                        EjecuteVbsFile(file.VbsFileName, csvOutputPath);

                        LastFileCreated = validations.GetLatestFile(@"\\" + csvOutputPath, ".csv");

                        if (file.VbsFileName != "ZSDR024.vbs" && file.VbsFileName != "ZSDR033.vbs")
                        {
                            new CleanCsv().CleanHeader(LastFileCreated);
                        }
                    }
                }
                else if (file == null)
                {
                    DateTime currentTime = DateTime.Now;
                    VbsFiles filteredVbsFiles;
                    if (validate == "Timer")
                    {
                        filteredVbsFiles = validations.FilterVbsFiles(vbsFiles, currentTime);
                    }
                    else if (validate == "Execute")
                    {
                        filteredVbsFiles = vbsFiles;
                    }
                    else
                    {
                        return;
                    }

                    if (filteredVbsFiles != null)
                    {
                        foreach (var filteredFile in filteredVbsFiles.vbsFiles)
                        {
                            EjecuteVbsFile (filteredFile.VbsFileName, filteredFile.CsvOutputPath);

                            LastFileCreated = validations.GetLatestFile(@"\\" + filteredFile.CsvOutputPath, ".csv");
                            if (filteredFile.VbsFileName != "ZSDR024.vbs" && filteredFile.VbsFileName != "ZSDR033.vbs")
                            {
                                new CleanCsv().CleanHeader(LastFileCreated);
                            }
                        }
                    }
                }
            }
        }

        private bool EjecuteVbsFile(string vbsFileName, string outputPath)
        {
            string vbsFilePath = Path.Combine(currentDirectory, "Resources\\VBS", vbsFileName);
            string obtainedValue = null;
            Process process = null;
            try
            {
                if (vbsFileName == "OB08.vbs")
                {
                    obtainedValue = Task.Run(async () => await change.ObtainTC()).Result;
                    process = Process.Start("wscript.exe", $"\"{vbsFilePath}\" \"{obtainedValue}\"");
                }
                else
                {
                    process = Process.Start("wscript.exe", $"\"{vbsFilePath}\"");
                }
                process.WaitForExit();
                _logs.SaveJson(vbsFileName + " ejecutado correctamente", "VBS","SUCCESS");
                return true; // Éxito
            }
            catch (Exception ex)
            {
                string mensaje = $"Error al ejecutar el archivo {vbsFileName} : {ex.Message}";
                _logs.SaveJson(mensaje, "VBS", "ERROR");
                return false; // Error
            }
        }
    }
}
