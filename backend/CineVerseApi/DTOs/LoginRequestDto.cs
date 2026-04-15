namespace CineVerseApi.DTOs;

public class LoginRequestDto
{
    public string NombreUsuario { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
}
