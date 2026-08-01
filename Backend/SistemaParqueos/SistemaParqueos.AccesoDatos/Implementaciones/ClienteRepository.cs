using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class ClienteRepository : RepositorioBase<Cliente, int>, IClienteRepository
{
    public ClienteRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    public async Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null)
    {
        return await DbSet.AnyAsync(c => c.Cedula == cedula && (excluirId == null || c.ClienteId != excluirId));
    }

    public override async Task EliminarAsync(int id)
    {
        var cliente = await DbSet.FindAsync(id);
        if (cliente is not null)
        {
            cliente.Activo = false;
            cliente.ActualizadoEn = DateTime.UtcNow;
            await Contexto.SaveChangesAsync();
        }
    }
}
