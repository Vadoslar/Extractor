using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Text.Json;

namespace ExtractorMaui.Functions.Data
{
    partial class MoveFunctions
    {
        private readonly string _jsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Resources", "Json", "moveFiles.json");
        private readonly LogsFunctions _logs = new();

        private static readonly JsonSerializerOptions _jsonOptionsCase = new()
        {
            PropertyNameCaseInsensitive = true,
        };
        private static readonly JsonSerializerOptions _jsonOptionsWrite = new()
        {
            WriteIndented = true,
        };
        public List<MoveFile> LoadJson()
        {
            if (!File.Exists(_jsonPath))
                return [];

            var json = File.ReadAllText(_jsonPath);
            json = MyRegex().Replace(json, "$1");

            var root = JsonSerializer.Deserialize<MoveFiles>(json,_jsonOptionsCase);

            return root?.moveFiles ?? [];
        }
        public Dictionary<bool, string> SaveJson(List<MoveFile> moveFiles)
        {
            foreach (var file in moveFiles)
            {
                if (ApplyRules(file) == false)
                {
                    return new Dictionary<bool, string>
                    {
                        { false, file.MoveFileName }
                    };
                }
            }

            var root = new MoveFiles { moveFiles = moveFiles };
            var json = JsonSerializer.Serialize(root, _jsonOptionsWrite);
            File.WriteAllText(_jsonPath, json);
            _logs.SaveJson("MoveFiles actualizado correctamente","MOVE","SUCCESS");
            return new Dictionary<bool, string>
            {
                { true, "Archivo guardado correctamente" }
            };
           
        }

        private static bool ApplyRules(MoveFile file)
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