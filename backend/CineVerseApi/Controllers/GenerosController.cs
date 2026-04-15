using CineVerseApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineVerseApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenerosController : ControllerBase
{
    private readonly CineVerseContext _context;

    public GenerosController(CineVerseContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var generos = await _context.Generos
            .OrderBy(g => g.Nombre)
            .Select(g => new { g.Id, g.Nombre })
            .ToListAsync();

        return Ok(generos);
    }
}
