namespace StudentDashboard.Models;

public class GradeEntry
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public float Weight { get; set; }
    public float Grade { get; set; }
    public Course? Course { get; set; }
}