namespace StudentDashboard.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string Professor { get; set; } = "";
    public string Term { get; set; } = "";
    public string Color { get; set; } = "#4e73df";
    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
}