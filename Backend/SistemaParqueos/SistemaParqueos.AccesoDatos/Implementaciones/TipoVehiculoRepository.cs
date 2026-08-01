using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class TipoVehiculoRepository : RepositorioBase<TipoVehiculo, int>, ITipoVehiculoRepository
{
    public TipoVehiculoRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    public async Task<bool> ExisteDescripcionAsync(string descripcion, int? excluirId = null)
    {
        return await DbSet.AnyAsync(t => t.Descripcion == descripcion && (excluirId == null || t.TipoVehiculoId != excluirId));
    }

    public override async Task EliminarAsync(int id)
    {
        var tipo = await DbSet.FindAsync(id);
        if (tipo is not null)
        {
            tipo.Activo = false;
            tipo.ActualizadoEn = DateTime.UtcNow;
            await Contexto.SaveChangesAsync();
        }
    }
}
