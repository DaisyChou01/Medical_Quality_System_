namespace MyProject.Models
{
    public class INPTSummary
    {
        public string? YearMonth { get; set; }
        public string? DeptName { get; set; }

        public int TotalInVisits { get; set; }
        public int TotalBedDays { get; set; }
        public double OccRate { get; set; }
        public double ALOS { get; set; }
    }
}
