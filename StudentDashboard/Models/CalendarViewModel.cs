namespace StudentDashboard.Models;

public class CalendarItem
{
    public string Title { get; set; } = "";
    public string CourseName { get; set; } = "";
    public string CourseColor { get; set; } = "";
    public DateTime Date { get; set; }
    public string Type { get; set; } = ""; // "Assignment" or "Assessment"
}

public class CalendarViewModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public List<CalendarItem> Items { get; set; } = new();
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
    public int DaysInMonth => DateTime.DaysInMonth(Year, Month);
    public int FirstDayOfWeek => (int)new DateTime(Year, Month, 1).DayOfWeek;
}