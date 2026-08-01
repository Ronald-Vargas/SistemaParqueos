using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IDashboardService
{
    Task<Respuesta<DashboardResumenDto>> ObtenerResumenAsync();
}
