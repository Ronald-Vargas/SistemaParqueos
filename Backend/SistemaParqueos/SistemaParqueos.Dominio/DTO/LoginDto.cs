using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class LoginRequestDto
{
    [Required]
    public string Usuario { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public DateTime ExpiraEn { get; set; }
}
