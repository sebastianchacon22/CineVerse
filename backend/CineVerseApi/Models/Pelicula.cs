namespace CineVerseApi.Models;

public class Pelicula
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int AnioEstreno { get; set; }
    public int DuracionMinutos { get; set; }
    public decimal Calificacion { get; set; }
    public string Director { get; set; } = string.Empty;
    public string? ImagenUrl { get; set; }
    public int GeneroId { get; set; }
    public DateTime FechaCreacion { get; set; }

    public Genero? Genero { get; set; }
}
