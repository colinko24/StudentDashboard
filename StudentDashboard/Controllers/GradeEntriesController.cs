using Microsoft.AspNetCore.Mvc;
using StudentDashboard.Models;

namespace StudentDashboard.Controllers;

public class GradeEntriesController : Controller
{
    private readonly AppDbContext _context;

    public GradeEntriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(GradeEntry entry)
    {
        _context.GradeEntries.Add(entry);
        await _context.SaveChangesAsync();
        return RedirectToAction("Details", "Courses", new { id = entry.CourseId });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var entry = await _context.GradeEntries.FindAsync(id);
        if (entry != null)
        {
            _context.GradeEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Courses", new { id = entry.CourseId });
        }
        return RedirectToAction("Index", "Courses");
    }
}