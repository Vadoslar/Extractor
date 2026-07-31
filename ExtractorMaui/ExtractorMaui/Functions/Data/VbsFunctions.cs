using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Text.Json;

namespace ExtractorMaui.Functions.Data
{
    partial class VbsFunctions
    {
        private readonly string _jsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Resources", "Json", "vbsFiles.json");
        private readonly LogsFunctions _logs = new();
        private static readonly JsonSerializerOptions _jsonOptionsCase = new()
        {
            PropertyNameCaseInsensitive = true,
        };
        private static readonly JsonSerializerOptions _jsonOptionsWrite = new()
        {
            WriteIndented = true,
        };

        public List<VbsFile> LoadJson()
        {
            if (!File.Exists(_jsonPath))
                return [];

            var json = File.ReadAllText(_jsonPath);
            json = MyRegex().Replace(json, "$1");

            var root = JsonSerializer.Deserialize<VbsFiles>(json,_jsonOptionsCase);

            return root?.vbsFiles ?? [];
        }
        public Dictionary<bool, string> SaveJson(List<VbsFile> vbsFiles)
        {
            foreach (var file in vbsFiles)
            {
                if (ApplyRules(file) == false)
                {
                    return new Dictionary<bool, string>
                    {
                        { false, file.VbsFileName }
                    };
                }
            }

            var root = new VbsFiles { vbsFiles = vbsFiles };
            var json = JsonSerializer.Serialize(root, _jsonOptionsWrite);
            File.WriteAllText(_jsonPath, json);
            _logs.SaveJson("VBS actualizados exitosamente", "VBS", "SUCCESS");
            return new Dictionary<bool, string>
            {
                { true, "Archivo guardado correctamente" }
            };
        }
        private static bool ApplyRules(VbsFile file)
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
            else if (file.ScheduleType == "Mensual" )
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
                    if(file.ExecutionTime == "00:00")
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