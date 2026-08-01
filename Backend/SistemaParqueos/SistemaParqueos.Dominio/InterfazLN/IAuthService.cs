using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IAuthService
{
    Respuesta<LoginResponseDto> Login(LoginRequestDto dto);
}
