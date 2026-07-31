namespace ExtractorMaui.Models
{
    internal class VbsFile {
        public required string VbsFileName { get; set; }
        public required string CsvOutputPath { get; set; }
        public required string ScheduleType { get; set; }
        public required string ExecutionTime { get; set; }
        public string? DayOfWeek { get; set; }
        public string? DayOfMonth { get; set; }
    }
}
