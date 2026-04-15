using CineVerseApi.DTOs;
using CineVerseApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineVerseApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PeliculasController : ControllerBase
{
    private readonly IPeliculaService _peliculaService;

    public PeliculasController(IPeliculaService peliculaService)
    {
        _peliculaService = peliculaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PeliculaRespuestaDto>>> ObtenerTodas([FromQuery] string? titulo, [FromQuery] int? generoId)
    {
        var peliculas = await _peliculaService.ObtenerTodasAsync(titulo, generoId);
        return Ok(peliculas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PeliculaRespuestaDto>> ObtenerPorId(int id)
    {
        var pelicula = await _peliculaService.ObtenerPorIdAsync(id);

        if (pelicula == null)
        {
            return NotFound(new { mensaje = "Película no encontrada." });
        }

        return Ok(pelicula);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<PeliculaRespuestaDto>> Crear([FromBody] PeliculaCrearDto dto)
    {
        var pelicula = await _peliculaService.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = pelicula.Id }, pelicula);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] PeliculaActualizarDto dto)
    {
        var actualizada = await _peliculaService.ActualizarAsync(id, dto);

        if (!actualizada)
        {
            return NotFound(new { mensaje = "Película no encontrada." });
        }

        return Ok(new { mensaje = "Película actualizada correctamente." });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminada = await _peliculaService.EliminarAsync(id);

        if (!eliminada)
        {
            return NotFound(new { mensaje = "Película no encontrada." });
        }

        return Ok(new { mensaje = "Película eliminada correctamente." });
    }
}
