using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuracion;

    public AuthService(IConfiguration configuracion)
    {
        _configuracion = configuracion;
    }

    public Respuesta<LoginResponseDto> Login(LoginRequestDto dto)
    {
        var usuarioValido = _configuracion["Autenticacion:Usuario"] ?? "admin";
        var passwordValido = _configuracion["Autenticacion:Password"] ?? "admin123";

        if (dto.Usuario != usuarioValido || dto.Password != passwordValido)
            throw new ExcepcionNegocio("Usuario o contraseña incorrectos.");

        var claveSecreta = _configuracion["Autenticacion:ClaveSecreta"]
            ?? "SistemaParqueos-ClaveSecretaDesarrollo-CambiarEnProduccion-2026";
        var expiracion = DateTime.UtcNow.AddHours(8);

        var claves = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));
        var credenciales = new SigningCredentials(claves, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, dto.Usuario),
            new Claim(ClaimTypes.Name, dto.Usuario)
        };

        var token = new JwtSecurityToken(
            issuer: "SistemaParqueos.API",
            audience: "SistemaParqueos.App",
            claims: claims,
            expires: expiracion,
            signingCredentials: credenciales);

        var tokenSerializado = new JwtSecurityTokenHandler().WriteToken(token);

        return Respuesta<LoginResponseDto>.Ok(new LoginResponseDto
        {
            Token = tokenSerializado,
            Usuario = dto.Usuario,
            ExpiraEn = expiracion
        }, "Inicio de sesión exitoso.");
    }
}
