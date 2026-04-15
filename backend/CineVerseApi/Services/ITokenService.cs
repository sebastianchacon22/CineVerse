namespace CineVerseApi.Services;

public interface ITokenService
{
    string GenerarToken(int usuarioId, string nombreUsuario, string rol);
}
