using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Text.Json;

namespace ExtractorMaui.Functions.Data
{
    partial class SendFunctions
    {
        private readonly string _jsonPath = Path.Combine(
          AppDomain.CurrentDomain.BaseDirectory, "Resources", "Json", "sendFiles.json");
        private LogsFunctions _logs = new();

        private static readonly JsonSerializerOptions _jsonOptionsCase = new()
        {
            PropertyNameCaseInsensitive = true,
        };
        private static readonly JsonSerializerOptions _jsonOptionsWrite = new()
        {
            WriteIndented = true,
        };

        public List<SendFile> LoadJson()
        {
            if (!File.Exists(_jsonPath))
                return [];

            var json = File.ReadAllText(_jsonPath);
            json = MyRegex().Replace(json, "$1");

            var root = JsonSerializer.Deserialize<SendFiles>(json, _jsonOptionsCase);

            return root?.sendFiles ?? [];
        }
        public Dictionary<bool, string> SaveJson(List<SendFile> sendFiles)
        {
            foreach (var file in sendFiles)
            {
                if (ApplyRules(file) == false)
                {
                    return new Dictionary<bool, string>
                    {
                        { false, file.SendFileName }
                    };
                }
            }

            var root = new SendFiles { sendFiles = sendFiles };
            var json = JsonSerializer.Serialize(root, _jsonOptionsWrite);
            File.WriteAllText(_jsonPath, json);
            _logs.SaveJson("Correos actualizados exitosamente", "EMAIL", "SUCCESS");
            return new Dictionary<bool, string>
            {
                { true, "Archivo guardado correctamente" }
            };
        }

        private static bool ApplyRules(SendFile file)
        {
            if (file.ScheduleType == "Diario")
            {
                file.DayOfWeek = "";
                file.DayOfMonth = "///";
            }
            else if (file.ScheduleType == "Semanal")
            {
                if (string.IsNullOrEmpty(file.DayOfWeek) || file.DayOfWeek == "///")
                {
                    return false;
                }
                file.DayOfMonth = "///";
            }
            else if (file.ScheduleType == "Mensual")
            {
                if (file.DayOfMonth == "///" || string.IsNullOrEmpty(file.DayOfMonth) || file.DayOfMonth == "0")
                {
                    return false;
                }
                file.DayOfWeek = "";
            }
            else if (string.IsNullOrEmpty(file.ScheduleType))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(file.ExecutionTime))
            {
                return false;
            }
            else
            {
                if (TimeSpan.TryParse(file.ExecutionTime, out TimeSpan time))
                {
                    file.ExecutionTime = time.ToString(@"hh\:mm");
                    if (file.ExecutionTime == "00:00")
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
        }

        [System.Text.RegularExpressions.GeneratedRegex(@",\s*([}\]])")]
        private static partial System.Text.RegularExpressions.Regex MyRegex();
    }
}
