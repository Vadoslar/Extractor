using ExtractorMaui.Functions.Data;
using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Text.Json;

namespace ExtractorMaui.Functions.Execute
{
    internal class CheckListFunc
    {
        private readonly LogsFunctions _logs = new();
        public void updateJsonCheck()
        {
            try
            {
                string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string MovejsonFilePath = Path.Combine(currentDirectory, "Resources", "Json", "moveFiles.json");
                string MovejsonData = File.ReadAllText(MovejsonFilePath);
                MoveFiles moveFilesData = JsonSerializer.Deserialize<MoveFiles>(MovejsonData);

                string CheckjsonFilePath = Path.Combine(currentDirectory, "Resources", "Json", "checkList.json");
                string CheckjsonData = File.ReadAllText(CheckjsonFilePath);
                CheckLists checkFilesData = JsonSerializer.Deserialize<CheckLists>(CheckjsonData);

                var movelistExist = moveFilesData.moveFiles
                .Where(mf => !checkFilesData.checkLists.Any(cl => cl.JsonName == mf.MoveFileName
                                                     && cl.ExecutionDay == mf.DayOfWeek
                                                     && cl.ScheduleType == mf.ScheduleType
                                                     && cl.DayOfMonth == mf.DayOfMonth))
                .ToList();

                if (movelistExist.Count == 0) { return; }

                var checklistExist = checkFilesData.checkLists
                .Where(x => moveFilesData.moveFiles.Any(cl => cl.MoveFileName == x.JsonName
                                                     && cl.DayOfWeek == x.ExecutionDay
                                                     && cl.ScheduleType == x.ScheduleType
                                                     && cl.DayOfMonth == x.DayOfMonth))
                .ToList();

                List<CheckList> UpdateItems = new List<CheckList>();

                foreach (var file in movelistExist)
                {
                    CheckList updateItem = new CheckList();
                    updateItem.JsonName = file.MoveFileName;
                    updateItem.LastExecution = DateTime.MinValue;
                    updateItem.ExecutionDay = file.DayOfWeek;
                    updateItem.ScheduleType = file.ScheduleType;
                    updateItem.DayOfMonth = file.DayOfMonth;
                    UpdateItems.Add(updateItem);
                }
                foreach (var file in checklistExist)
                {
                    CheckList updateItem = new CheckList();
                    updateItem.JsonName = file.JsonName;
                    updateItem.LastExecution = file.LastExecution;
                    updateItem.ExecutionDay = file.ExecutionDay;
                    updateItem.ScheduleType = file.ScheduleType;
                    updateItem.DayOfMonth = file.DayOfMonth;
                    UpdateItems.Add(updateItem);
                }

                string checkFilesUpdateData = JsonSerializer.Serialize(UpdateItems);
                var container = new CheckLists { checkLists = UpdateItems };
                var options = new JsonSerializerOptions { WriteIndented = true };
                string checkUpdateData = JsonSerializer.Serialize(container, options);
                _logs.SaveJson("Dias verificados exitosamente", "CHECK", "SUCCESS");
                File.WriteAllText(CheckjsonFilePath, checkUpdateData);
            }
            catch
            {
                _logs.SaveJson("Dias verificados sin exito", "CHECK", "ERROR");
            }

        }
    }
}
