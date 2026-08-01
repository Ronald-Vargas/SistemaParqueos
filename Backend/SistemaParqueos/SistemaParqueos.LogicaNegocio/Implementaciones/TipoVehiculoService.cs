using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class TipoVehiculoService : ITipoVehiculoService
{
    private readonly ITipoVehiculoRepository _repositorio;

    public TipoVehiculoService(ITipoVehiculoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    private static TipoVehiculoResponseDto Mapear(TipoVehiculo t) => new()
    {
        TipoVehiculoId = t.TipoVehiculoId,
        Descripcion = t.Descripcion,
        Activo = t.Activo
    };

    public async Task<Respuesta<IEnumerable<TipoVehiculoResponseDto>>> ObtenerTodosAsync()
    {
        var tipos = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<TipoVehiculoResponseDto>>.Ok(tipos.Select(Mapear));
    }

    public async Task<Respuesta<TipoVehiculoResponseDto>> ObtenerPorIdAsync(int id)
    {
        var tipo = await _repositorio.ObtenerPorIdAsync(id);
        if (tipo is null)
            throw new ExcepcionNoEncontrado($"No se encontró el tipo de vehículo con id {id}.");

        return Respuesta<TipoVehiculoResponseDto>.Ok(Mapear(tipo));
    }

    public async Task<Respuesta<TipoVehiculoResponseDto>> CrearAsync(TipoVehiculoRequestDto dto)
    {
        if (await _repositorio.ExisteDescripcionAsync(dto.Descripcion))
            throw new ExcepcionNegocio($"Ya existe un tipo de vehículo con la descripción '{dto.Descripcion}'.");

        var tipo = new TipoVehiculo
        {
            Descripcion = dto.Descripcion,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        tipo = await _repositorio.CrearAsync(tipo);
        return Respuesta<TipoVehiculoResponseDto>.Ok(Mapear(tipo), "Tipo de vehículo creado correctamente.");
    }

    public async Task<Respuesta<TipoVehiculoResponseDto>> ActualizarAsync(int id, TipoVehiculoRequestDto dto)
    {
        var tipo = await _repositorio.ObtenerPorIdAsync(id);
        if (tipo is null)
            throw new ExcepcionNoEncontrado($"No se encontró el tipo de vehículo con id {id}.");

        if (await _repositorio.ExisteDescripcionAsync(dto.Descripcion, id))
            throw new ExcepcionNegocio($"Ya existe un tipo de vehículo con la descripción '{dto.Descripcion}'.");

        tipo.Descripcion = dto.Descripcion;
        tipo.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(tipo);
        return Respuesta<TipoVehiculoResponseDto>.Ok(Mapear(tipo), "Tipo de vehículo actualizado correctamente.");
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id)
    {
        if (!await _repositorio.ExisteAsync(id))
            throw new ExcepcionNoEncontrado($"No se encontró el tipo de vehículo con id {id}.");

        await _repositorio.EliminarAsync(id);
        return Respuesta<bool>.Ok(true, "Tipo de vehículo desactivado correctamente.");
    }
}
