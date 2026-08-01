using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoRepository _repositorio;
    private readonly IClienteRepository _clienteRepositorio;
    private readonly ITipoVehiculoRepository _tipoVehiculoRepositorio;

    public VehiculoService(
        IVehiculoRepository repositorio,
        IClienteRepository clienteRepositorio,
        ITipoVehiculoRepository tipoVehiculoRepositorio)
    {
        _repositorio = repositorio;
        _clienteRepositorio = clienteRepositorio;
        _tipoVehiculoRepositorio = tipoVehiculoRepositorio;
    }

    private static VehiculoResponseDto Mapear(Vehiculo v) => new()
    {
        VehiculoId = v.VehiculoId,
        ClienteId = v.ClienteId,
        ClienteNombre = v.Cliente is null ? null : $"{v.Cliente.Nombre} {v.Cliente.Apellidos}",
        TipoVehiculoId = v.TipoVehiculoId,
        TipoVehiculoDescripcion = v.TipoVehiculo?.Descripcion,
        Placa = v.Placa,
        Marca = v.Marca,
        Modelo = v.Modelo,
        Color = v.Color,
        Activo = v.Activo
    };

    public async Task<Respuesta<IEnumerable<VehiculoResponseDto>>> ObtenerTodosAsync()
    {
        var vehiculos = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<VehiculoResponseDto>>.Ok(vehiculos.Select(Mapear));
    }

    public async Task<Respuesta<VehiculoResponseDto>> ObtenerPorIdAsync(int id)
    {
        var vehiculo = await _repositorio.ObtenerPorIdAsync(id);
        if (vehiculo is null)
            throw new ExcepcionNoEncontrado($"No se encontró el vehículo con id {id}.");

        return Respuesta<VehiculoResponseDto>.Ok(Mapear(vehiculo));
    }

    public async Task<Respuesta<VehiculoResponseDto>> CrearAsync(VehiculoRequestDto dto)
    {
        if (!await _clienteRepositorio.ExisteAsync(dto.ClienteId))
            throw new ExcepcionNegocio($"El cliente con id {dto.ClienteId} no existe. El cliente es obligatorio.");

        if (!await _tipoVehiculoRepositorio.ExisteAsync(dto.TipoVehiculoId))
            throw new ExcepcionNegocio($"El tipo de vehículo con id {dto.TipoVehiculoId} no existe.");

        if (await _repositorio.ExistePlacaAsync(dto.Placa))
            throw new ExcepcionNegocio($"Ya existe un vehículo registrado con la placa {dto.Placa}.");

        var vehiculo = new Vehiculo
        {
            ClienteId = dto.ClienteId,
            TipoVehiculoId = dto.TipoVehiculoId,
            Placa = dto.Placa,
            Marca = dto.Marca,
            Modelo = dto.Modelo,
            Color = dto.Color,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        vehiculo = await _repositorio.CrearAsync(vehiculo);
        var creado = await _repositorio.ObtenerPorIdAsync(vehiculo.VehiculoId);
        return Respuesta<VehiculoResponseDto>.Ok(Mapear(creado!), "Vehículo creado correctamente.");
    }

    public async Task<Respuesta<VehiculoResponseDto>> ActualizarAsync(int id, VehiculoRequestDto dto)
    {
        var vehiculo = await _repositorio.ObtenerPorIdAsync(id);
        if (vehiculo is null)
            throw new ExcepcionNoEncontrado($"No se encontró el vehículo con id {id}.");

        if (!await _clienteRepositorio.ExisteAsync(dto.ClienteId))
            throw new ExcepcionNegocio($"El cliente con id {dto.ClienteId} no existe. El cliente es obligatorio.");

        if (!await _tipoVehiculoRepositorio.ExisteAsync(dto.TipoVehiculoId))
            throw new ExcepcionNegocio($"El tipo de vehículo con id {dto.TipoVehiculoId} no existe.");

        if (await _repositorio.ExistePlacaAsync(dto.Placa, id))
            throw new ExcepcionNegocio($"Ya existe un vehículo registrado con la placa {dto.Placa}.");

        vehiculo.ClienteId = dto.ClienteId;
        vehiculo.TipoVehiculoId = dto.TipoVehiculoId;
        vehiculo.Placa = dto.Placa;
        vehiculo.Marca = dto.Marca;
        vehiculo.Modelo = dto.Modelo;
        vehiculo.Color = dto.Color;
        vehiculo.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(vehiculo);
        var actualizado = await _repositorio.ObtenerPorIdAsync(id);
        return Respuesta<VehiculoResponseDto>.Ok(Mapear(actualizado!), "Vehículo actualizado correctamente.");
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id)
    {
        if (!await _repositorio.ExisteAsync(id))
            throw new ExcepcionNoEncontrado($"No se encontró el vehículo con id {id}.");

        await _repositorio.EliminarAsync(id);
        return Respuesta<bool>.Ok(true, "Vehículo desactivado correctamente.");
    }
}
