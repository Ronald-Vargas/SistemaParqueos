using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class DashboardService : IDashboardService
{
    private readonly IIngresoVehiculoRepository _ingresoRepositorio;
    private readonly IEspacioParqueoRepository _espacioRepositorio;
    private readonly IFacturaRepository _facturaRepositorio;

    public DashboardService(
        IIngresoVehiculoRepository ingresoRepositorio,
        IEspacioParqueoRepository espacioRepositorio,
        IFacturaRepository facturaRepositorio)
    {
        _ingresoRepositorio = ingresoRepositorio;
        _espacioRepositorio = espacioRepositorio;
        _facturaRepositorio = facturaRepositorio;
    }

    public async Task<Respuesta<DashboardResumenDto>> ObtenerResumenAsync()
    {
        var hoy = DateTime.UtcNow;

        var resumen = new DashboardResumenDto
        {
            VehiculosIngresadosHoy = await _ingresoRepositorio.ContarIngresadosHoyAsync(),
            EspaciosDisponibles = await _espacioRepositorio.ContarDisponiblesAsync(),
            FacturacionDiaria = await _facturaRepositorio.ObtenerFacturacionDiariaAsync(hoy),
            FacturacionMensual = await _facturaRepositorio.ObtenerFacturacionMensualAsync(hoy.Year, hoy.Month)
        };

        return Respuesta<DashboardResumenDto>.Ok(resumen);
    }
}
