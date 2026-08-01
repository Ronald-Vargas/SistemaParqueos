using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD;

public interface IClienteRepository : IRepositorioBase<Cliente, int>
{
    Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null);
}
