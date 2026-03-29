namespace StudentDashboard.Models;

using System.ComponentModel.DataAnnotations;

public class Assignment
{
    public int Id { get; set; }

    [Display(Name = "Course ID")]
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
 
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; }
    public float Weight { get; set; }
    public string Status { get; set; } = "Todo";
    public float? Grade { get; set; }
    public Course? Course { get; set; }
}                                                       