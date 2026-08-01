using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repositorio;

    public ClienteService(IClienteRepository repositorio)
    {
        _repositorio = repositorio;
    }

    private static ClienteResponseDto Mapear(Cliente c) => new()
    {
        ClienteId = c.ClienteId,
        Nombre = c.Nombre,
        Apellidos = c.Apellidos,
        Cedula = c.Cedula,
        Telefono = c.Telefono,
        Correo = c.Correo,
        Activo = c.Activo,
        CreadoEn = c.CreadoEn
    };

    public async Task<Respuesta<IEnumerable<ClienteResponseDto>>> ObtenerTodosAsync()
    {
        var clientes = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<ClienteResponseDto>>.Ok(clientes.Select(Mapear));
    }

    public async Task<Respuesta<ClienteResponseDto>> ObtenerPorIdAsync(int id)
    {
        var cliente = await _repositorio.ObtenerPorIdAsync(id);
        if (cliente is null)
            throw new ExcepcionNoEncontrado($"No se encontró el cliente con id {id}.");

        return Respuesta<ClienteResponseDto>.Ok(Mapear(cliente));
    }

    public async Task<Respuesta<ClienteResponseDto>> CrearAsync(ClienteRequestDto dto)
    {
        if (await _repositorio.ExisteCedulaAsync(dto.Cedula))
            throw new ExcepcionNegocio($"Ya existe un cliente registrado con la cédula {dto.Cedula}.");

        var cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Cedula = dto.Cedula,
            Telefono = dto.Telefono,
            Correo = dto.Correo,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        cliente = await _repositorio.CrearAsync(cliente);
        return Respuesta<ClienteResponseDto>.Ok(Mapear(cliente), "Cliente creado correctamente.");
    }

    public async Task<Respuesta<ClienteResponseDto>> ActualizarAsync(int id, ClienteRequestDto dto)
    {
        var cliente = await _repositorio.ObtenerPorIdAsync(id);
        if (cliente is null)
            throw new ExcepcionNoEncontrado($"No se encontró el cliente con id {id}.");

        if (await _repositorio.ExisteCedulaAsync(dto.Cedula, id))
            throw new ExcepcionNegocio($"Ya existe un cliente registrado con la cédula {dto.Cedula}.");

        cliente.Nombre = dto.Nombre;
        cliente.Apellidos = dto.Apellidos;
        cliente.Cedula = dto.Cedula;
        cliente.Telefono = dto.Telefono;
        cliente.Correo = dto.Correo;
        cliente.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(cliente);
        return Respuesta<ClienteResponseDto>.Ok(Mapear(cliente), "Cliente actualizado correctamente.");
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id)
    {
        if (!await _repositorio.ExisteAsync(id))
            throw new ExcepcionNoEncontrado($"No se encontró el cliente con id {id}.");

        await _repositorio.EliminarAsync(id);
        return Respuesta<bool>.Ok(true, "Cliente desactivado correctamente.");
    }
}
