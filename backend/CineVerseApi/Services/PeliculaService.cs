using CineVerseApi.Data;
using CineVerseApi.DTOs;
using CineVerseApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CineVerseApi.Services;

public class PeliculaService : IPeliculaService
{
    private readonly CineVerseContext _context;

    public PeliculaService(CineVerseContext context)
    {
        _context = context;
    }

    public async Task<List<PeliculaRespuestaDto>> ObtenerTodasAsync(string? titulo, int? generoId)
    {
        var query = _context.Peliculas
            .Include(p => p.Genero)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(titulo))
        {
            query = query.Where(p => p.Titulo.Contains(titulo));
        }

        if (generoId.HasValue)
        {
            query = query.Where(p => p.GeneroId == generoId.Value);
        }

        return await query
            .OrderBy(p => p.Titulo)
            .Select(p => new PeliculaRespuestaDto
            {
                Id = p.Id,
                Titulo = p.Titulo,
                Descripcion = p.Descripcion,
                AnioEstreno = p.AnioEstreno,
                DuracionMinutos = p.DuracionMinutos,
                Calificacion = p.Calificacion,
                Director = p.Director,
                ImagenUrl = p.ImagenUrl,
                GeneroId = p.GeneroId,
                NombreGenero = p.Genero != null ? p.Genero.Nombre : string.Empty
            })
            .ToListAsync();
    }

    public async Task<PeliculaRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        return await _context.Peliculas
            .Include(p => p.Genero)
            .Where(p => p.Id == id)
            .Select(p => new PeliculaRespuestaDto
            {
                Id = p.Id,
                Titulo = p.Titulo,
                Descripcion = p.Descripcion,
                AnioEstreno = p.AnioEstreno,
                DuracionMinutos = p.DuracionMinutos,
                Calificacion = p.Calificacion,
                Director = p.Director,
                ImagenUrl = p.ImagenUrl,
                GeneroId = p.GeneroId,
                NombreGenero = p.Genero != null ? p.Genero.Nombre : string.Empty
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PeliculaRespuestaDto> CrearAsync(PeliculaCrearDto dto)
    {
        var pelicula = new Pelicula
        {
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            AnioEstreno = dto.AnioEstreno,
            DuracionMinutos = dto.DuracionMinutos,
            Calificacion = dto.Calificacion,
            Director = dto.Director,
            ImagenUrl = dto.ImagenUrl,
            GeneroId = dto.GeneroId,
            FechaCreacion = DateTime.Now
        };

        _context.Peliculas.Add(pelicula);
        await _context.SaveChangesAsync();

        var creada = await ObtenerPorIdAsync(pelicula.Id);
        return creada!;
    }

    public async Task<bool> ActualizarAsync(int id, PeliculaActualizarDto dto)
    {
        var pelicula = await _context.Peliculas.FirstOrDefaultAsync(p => p.Id == id);

        if (pelicula == null)
        {
            return false;
        }

        pelicula.Titulo = dto.Titulo;
        pelicula.Descripcion = dto.Descripcion;
        pelicula.AnioEstreno = dto.AnioEstreno;
        pelicula.DuracionMinutos = dto.DuracionMinutos;
        pelicula.Calificacion = dto.Calificacion;
        pelicula.Director = dto.Director;
        pelicula.ImagenUrl = dto.ImagenUrl;
        pelicula.GeneroId = dto.GeneroId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var pelicula = await _context.Peliculas.FirstOrDefaultAsync(p => p.Id == id);

        if (pelicula == null)
        {
            return false;
        }

        _context.Peliculas.Remove(pelicula);
        await _context.SaveChangesAsync();
        return true;
    }
}
