using CineVerseApi.DTOs;

namespace CineVerseApi.Services;

public interface IPeliculaService
{
    Task<List<PeliculaRespuestaDto>> ObtenerTodasAsync(string? titulo, int? generoId);
    Task<PeliculaRespuestaDto?> ObtenerPorIdAsync(int id);
    Task<PeliculaRespuestaDto> CrearAsync(PeliculaCrearDto dto);
    Task<bool> ActualizarAsync(int id, PeliculaActualizarDto dto);
    Task<bool> EliminarAsync(int id);
}
