namespace StudentDashboard.Models;

public class Assessment
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public DateTime Date { get; set; }
    public float Weight { get; set; }
    public string Type { get; set; } = "Quiz"; // Quiz / Midterm / Final / Other
    public float? Grade { get; set; }
    public Course? Course { get; set; }
}