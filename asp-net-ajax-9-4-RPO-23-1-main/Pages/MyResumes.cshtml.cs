using aspnetWebApp.Data;
using aspnetWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace aspnetWebApp.Pages;

[Authorize]
public class MyResumesModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public MyResumesModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Student> Students { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        Students = await _context.Students
            .AsNoTracking()
            .Where(student => student.UserId == userId)
            .OrderByDescending(student => student.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Ищем резюме одновременно по его ID и ID текущего пользователя.
        var student = await _context.Students
            .FirstOrDefaultAsync(student => student.Id == id && student.UserId == userId);

        if (student == null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return RedirectToPage();
    }
}
