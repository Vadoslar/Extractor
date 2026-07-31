using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace ExtractorMaui.Functions.Data
{
    internal class DataValidations
    {
        public static bool RightTime(string time)
        { // Formato esperado: 24 horas (HH:mm)
            return DateTime.TryParseExact(time, "HH:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _);
        }
        public VbsFiles FilterVbsFiles(VbsFiles vbsFiles, DateTime dateTimeNow)
        {
            VbsFiles filesToExecute = new VbsFiles();
            bool ejecuteNow;
            foreach (var item in vbsFiles.vbsFiles)
            {
                ejecuteNow = ValidateExecutionFrequency(item, dateTimeNow);
                if (ejecuteNow)
                {
                    filesToExecute.vbsFiles.Add(item);
                }
            }
            return filesToExecute;
        }
        private bool ValidateExecutionFrequency(VbsFile file, DateTime now)
        {
            DateTime timeExecution = DateTime.ParseExact(file.ExecutionTime, "HH:mm", CultureInfo.InvariantCulture);

            switch (file.ScheduleType)
            {
                case "Mensual":
                    if (now.Day.ToString() == file.DayOfMonth.ToString())
                    {
                        if (ValidateExecutionTime(now.TimeOfDay, timeExecution.TimeOfDay))
                        {
                            return true;
                        }
                    }
                    break;
                case "Semanal":
                    CultureInfo culturaMX = new CultureInfo("es-MX");
                    string diaActual = culturaMX.TextInfo.ToTitleCase(now.ToString("dddd", culturaMX));
                    if (diaActual == file.DayOfWeek.ToString())
                    {
                        if (ValidateExecutionTime(now.TimeOfDay, timeExecution.TimeOfDay))
                        {
                            return true;
                        }
                    }
                    break;
                case "Diario":
                    if (ValidateExecutionTime(now.TimeOfDay, timeExecution.TimeOfDay))
                    {
                        return true;
                    }
                    break;
                default:
                    break;
            }
            return false;
        }
        public bool ValidateExecutionTime(TimeSpan timeNow, TimeSpan fileTime)
        {
            var minutesDiference = timeNow - fileTime;
            if (((minutesDiference.TotalMinutes) > 0 && (minutesDiference.TotalMinutes) <= 1))
            {
                return true;
            }
            return false;
        }
        public string GetLatestFile(string folderPath, string extension)
        {
            try
            {
                var files = Directory.GetFiles(folderPath, $"*{extension}");
                var latestFile = files.Select(f => new FileInfo(f))
                                      .OrderByDescending(fi => fi.LastWriteTime)
                                      .FirstOrDefault();
                return latestFile?.FullName;
            }
            catch (Exception ex)
            {
                string mensaje = $"Error en la ruta: {folderPath} {ex.Message}";
                return null;
            }
        }
    }
}
