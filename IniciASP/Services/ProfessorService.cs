using InstitutApp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IniciASP.Services;

public class ProfessorService
{
    private readonly InstitutContext _context;

    public ProfessorService(InstitutContext context)
    {
        _context = context;
    }

    // GET /api/professor
    public async Task<IActionResult> GetAll()
    {
        List<Professor> professors = await _context.Professor.ToListAsync();
        return new OkObjectResult(professors);
    }

    // GET /api/professor/{id}
    public async Task<IActionResult> GetById(int id)
    {
        Professor? p = await _context.Professor.FindAsync(id);
        if (p == null)
            return new NotFoundObjectResult("No existeix el professor " + id);
        return new OkObjectResult(p);
    }
}
