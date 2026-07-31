using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Text.Json;

namespace ExtractorMaui.Functions.Execute
{
    internal class PrepareVbs
    {
        string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        public void PrepareBase(string name, string json, int days)
        {
            string FilePath = Path.Combine(currentDirectory, "Resources", "Json", json);
            string jsonString = File.ReadAllText(FilePath);

            VbsFiles vbsData;
            MoveFiles moveData;
            SendFiles sendFiles;
            dynamic target;
            dynamic data;
            var props = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            switch (json)
            {
                case "vbsFiles.json":
                    vbsData = JsonSerializer.Deserialize<VbsFiles>(jsonString, props);
                    data = vbsData;
                    target = vbsData.vbsFiles.FirstOrDefault(f => f.VbsFileName == name);
                    break;
                case "moveFiles.json":
                    moveData = JsonSerializer.Deserialize<MoveFiles>(jsonString, props);
                    data = moveData;
                    target = moveData.moveFiles.FirstOrDefault(f => f.MoveFileName == name);
                    break;
                case "sendFiles.json":
                    sendFiles = JsonSerializer.Deserialize<SendFiles>(jsonString, props);
                    data = sendFiles;
                    target = sendFiles.sendFiles.FirstOrDefault(f => f.SendFileName == name);
                    break;
                default:
                    target = null;
                    data = null;
                    break;
            }

            if (target != null)
            {
                target.DayOfMonth = DeterminateDayOfMonth(days);
            }
            else
            {
                return;
            }
            var propSave = new JsonSerializerOptions { WriteIndented = true };
            string nuevoJson = JsonSerializer.Serialize(data, propSave);
            File.WriteAllText(FilePath, nuevoJson);
        }

        public string DeterminateDayOfMonth(int day)
        {
            DateTime primerDia = new DateTime(DateTime.Today.Year, DateTime.Today.Month, day);
            while (primerDia.DayOfWeek == DayOfWeek.Saturday || primerDia.DayOfWeek == DayOfWeek.Sunday)
            {
                primerDia = primerDia.AddDays(1);
            }
            return primerDia.Day.ToString();
        }
    }
}
