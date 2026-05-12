namespace MyProject.Models
{
    public class OPDSummary
    {
        public string? YearMonth { get; set; }
        public string? DeptName { get; set; }

        public int TotalVisits { get; set; }
        public int FirstVisits { get; set; }
        public double FirstVisitRate { get; set; }
    }
}
