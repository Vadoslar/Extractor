namespace ExtractorMaui.Models
{
    public class SendFile
    {
        public required string SendFileName { get; set; }
        public required string OutputPath { get; set; }
        public required string ScheduleType { get; set; }
        public required string ExecutionTime { get; set; }
        public required List<string> Emails { get; set; }
        public string ?DayOfWeek { get; set; }
        public string ?DayOfMonth { get; set; }
    }
}
