using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace ExtractorMaui.Functions.Data
{
    partial class LogsFunctions
    {

        private readonly string _jsonPath = Path.Combine(
           AppDomain.CurrentDomain.BaseDirectory, "Resources", "Json", "logsFiles.json");

        private static readonly JsonSerializerOptions _jsonOptionsCase = new()
        {
            PropertyNameCaseInsensitive = true,
        };
        private static readonly JsonSerializerOptions _jsonOptionsWrite = new()
        {
            WriteIndented = true,
        };
        public List<Log> LoadJson()
        {
            if (!File.Exists(_jsonPath))
                return [];

            var json = File.ReadAllText(_jsonPath);
            json = MyRegex().Replace(json, "$1");

            var root = JsonSerializer.Deserialize<Logs>(json, _jsonOptionsCase);

            return root?.logs ?? [];
        }
        public void SaveJson(string action, string type, string status)
        {
            Log log = new Log
            {
                Action = action,
                Date = DateTime.Now,
                IP = GetLocalIPAddress(),
                OS = GetOS(),
                Type = type,
                Status = status
            };
            var json = File.ReadAllText(_jsonPath);
            Logs logs = JsonSerializer.Deserialize<Logs>(json, _jsonOptionsCase);
            logs.logs.Add(log);
            var update = JsonSerializer.Serialize(logs, _jsonOptionsWrite);
            File.WriteAllText(_jsonPath, update);
        }
        private string GetLocalIPAddress()
        {
            string localIP = "No IP found";
            foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }
            return localIP;
        }
        private string GetOS()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return "Windows";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return "Linux";
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "macOS";
            else
                return "Unknown OS";
        }
        public static bool RightTime(string time) // Formato esperado: 24 horas (HH:mm)
        {
            return DateTime.TryParseExact(time, "HH:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _);
        }
        [System.Text.RegularExpressions.GeneratedRegex(@",\s*([}\]])")]
        private static partial System.Text.RegularExpressions.Regex MyRegex();

    }
}
