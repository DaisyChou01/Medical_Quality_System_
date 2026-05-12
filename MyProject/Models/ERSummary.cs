namespace MyProject.Models
{
    public class ERSummary
    {
        public string? YearMonth { get; set; }
        public string? Triage { get; set; }

        public int TotalERVisits { get; set; }
        public int TotalBordings { get; set; }
        public int TotalAdmitted { get; set; }
        public double AdmissionRate { get; set; }

    }
}
