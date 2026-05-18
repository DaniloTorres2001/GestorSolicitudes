using GestorSolicitudes.Api.Data;
using GestorSolicitudes.Api.DTOs;
using GestorSolicitudes.Api.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorSolicitudes.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtHelper _jwtHelper;

    public AuthController(AppDbContext context, JwtHelper jwtHelper)
    {
        _context = context;
        _jwtHelper = jwtHelper;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Username == request.Username && x.Activo);

        if (usuario is null)
        {
            return Unauthorized("Usuario o contraseña incorrectos.");
        }

        var passwordValida = BCrypt.Net.BCrypt.Verify(
            request.Password,
            usuario.PasswordHash
        );

        if (!passwordValida)
        {
            return Unauthorized("Usuario o contraseña incorrectos.");
        }

        var token = _jwtHelper.GenerateToken(usuario, out var expiration);

        return Ok(new LoginResponseDto
        {
            Token = token,
            Username = usuario.Username,
            Rol = usuario.Rol.ToString(),
            ExpiraEn = expiration
        });
    }
}