namespace MyProject.Models
{
    public class ProjectDetailViewModel
    {
        public Project MainProject { get; set; }
        public string? CreatorName { get; set; }
        public bool IsOverdue { get; set; }
        public List<Employee>? TeamMembers { get; set; }
    }
}
