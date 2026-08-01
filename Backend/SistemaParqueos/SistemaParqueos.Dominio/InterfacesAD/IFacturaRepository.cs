using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD;

public interface IFacturaRepository : IRepositorioBase<Factura, int>
{
    Task<decimal> ObtenerFacturacionDiariaAsync(DateTime fecha);
    Task<decimal> ObtenerFacturacionMensualAsync(int anio, int mes);
}
