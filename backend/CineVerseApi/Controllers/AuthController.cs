using CineVerseApi.Data;
using CineVerseApi.DTOs;
using CineVerseApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineVerseApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly CineVerseContext _context;
    private readonly ITokenService _tokenService;

    public AuthController(CineVerseContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == dto.NombreUsuario);

        if (usuario == null)
        {
            return Unauthorized(new { mensaje = "Usuario o clave incorrectos." });
        }

        var claveValida = BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.ClaveHash);

        if (!claveValida)
        {
            return Unauthorized(new { mensaje = "Usuario o clave incorrectos." });
        }

        var token = _tokenService.GenerarToken(usuario.Id, usuario.NombreUsuario, usuario.Rol);

        return Ok(new LoginResponseDto
        {
            Token = token,
            NombreUsuario = usuario.NombreUsuario,
            Rol = usuario.Rol
        });
    }
}
