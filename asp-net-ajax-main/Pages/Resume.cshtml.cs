using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Models;
using aspnetWebApp.Data;

namespace aspnetWebApp.Pages;

public class ResumeModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public ResumeModel(ApplicationDbContext context)
    {
        _context = context;
    }
    public Student Resume { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(student => student.Id == id);
        if (student == null)
        {
            return NotFound();
        }
        Resume = student;
        return Page();
    }
}




    // public IActionResult OnGet(int id)
    // {
    //     Resume = CreateResumeModel.Students
    //     .FirstOrDefault(student => student.Id == id);
    //     if (Resume == null)
    //     {
    //         return NotFound();
    //     }
    //     return Page();
    // }