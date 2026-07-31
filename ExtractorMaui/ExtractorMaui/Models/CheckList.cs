namespace ExtractorMaui.Models
{
    public class CheckList
    {
        public string ?JsonName { get; set; }
        public DateTime LastExecution { get; set; }
        public string ?ExecutionDay { get; set; }
        public  string ?ScheduleType { get; set; }
        public string ?DayOfMonth { get; set; }
    }
}
