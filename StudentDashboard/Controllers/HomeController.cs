using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentDashboard.Models;

namespace StudentDashboard.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? year, int? month)
    {
        var now = DateTime.Today;
        var y = year ?? now.Year;
        var m = month ?? now.Month;

        var start = new DateTime(y, m, 1);
        var end = start.AddMonths(1);

        var courses = await _context.Courses.ToListAsync();

        var colors = new List<string>
        {
            "#4e73df", "#e74a3b", "#1cc88a", "#f6c23e",
            "#36b9cc", "#858796", "#fd7e14", "#6f42c1"
        };

        var courseColorMap = courses
            .Select((c, i) => new { c.Id, Color = string.IsNullOrEmpty(c.Color) ? colors[i % colors.Count] : c.Color })
            .ToDictionary(x => x.Id, x => x.Color);

        var assignments = await _context.Assignments
            .Include(a => a.Course)
            .Where(a => a.DueDate >= start && a.DueDate < end)
            .ToListAsync();

        var assessments = await _context.Assessments
            .Include(a => a.Course)
            .Where(a => a.Date >= start && a.Date < end)
            .ToListAsync();

        var items = new List<CalendarItem>();

        foreach (var a in assignments)
            items.Add(new CalendarItem
            {
                Title = a.Title,
                CourseName = a.Course?.Code ?? "",
                CourseColor = courseColorMap.GetValueOrDefault(a.CourseId, "#4e73df"),
                Date = a.DueDate,
                Type = "Assignment"
            });

        foreach (var a in assessments)
            items.Add(new CalendarItem
            {
                Title = a.Title,
                CourseName = a.Course?.Code ?? "",
                CourseColor = courseColorMap.GetValueOrDefault(a.CourseId, "#4e73df"),
                Date = a.Date,
                Type = "Assessment"
            });

        var vm = new CalendarViewModel
        {
            Year = y,
            Month = m,
            Items = items
        };

        return View(vm);
    }
}