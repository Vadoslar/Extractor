    namespace ExtractorMaui.Models
{
    internal class MoveFile
    {
        public required bool Status {  get; set; }  
        public required string MoveFileName { get; set; }
        public required string OriginalPath { get; set; }
        public required string DestinyPath { get; set; }
        public required string ScheduleType { get; set; }
        public required string ExecutionTime { get; set; }
        public string ?DayOfWeek { get; set; }
        public string ?DayOfMonth { get; set; }

    }
}
