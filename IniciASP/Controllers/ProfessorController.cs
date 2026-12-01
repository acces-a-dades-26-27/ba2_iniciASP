using IniciASP.Services;
using Microsoft.AspNetCore.Mvc;

namespace IniciASP.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessorController : ControllerBase
{
    private readonly ProfessorService _service;

    public ProfessorController(ProfessorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return await _service.GetAll();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return await _service.GetById(id);
    }
}
