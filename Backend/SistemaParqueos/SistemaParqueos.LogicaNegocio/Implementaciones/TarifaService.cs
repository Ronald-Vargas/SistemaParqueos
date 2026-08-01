using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class TarifaService : ITarifaService
{
    private readonly ITarifaRepository _repositorio;
    private readonly ITipoVehiculoRepository _tipoVehiculoRepositorio;

    public TarifaService(ITarifaRepository repositorio, ITipoVehiculoRepository tipoVehiculoRepositorio)
    {
        _repositorio = repositorio;
        _tipoVehiculoRepositorio = tipoVehiculoRepositorio;
    }

    private static TarifaResponseDto Mapear(Tarifa t) => new()
    {
        TarifaId = t.TarifaId,
        TipoVehiculoId = t.TipoVehiculoId,
        TipoVehiculoDescripcion = t.TipoVehiculo?.Descripcion,
        Descripcion = t.Descripcion,
        MontoHora = t.MontoHora,
        Activo = t.Activo
    };

    public async Task<Respuesta<IEnumerable<TarifaResponseDto>>> ObtenerTodosAsync()
    {
        var tarifas = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<TarifaResponseDto>>.Ok(tarifas.Select(Mapear));
    }

    public async Task<Respuesta<TarifaResponseDto>> ObtenerPorIdAsync(int id)
    {
        var tarifa = await _repositorio.ObtenerPorIdAsync(id);
        if (tarifa is null)
            throw new ExcepcionNoEncontrado($"No se encontró la tarifa con id {id}.");

        return Respuesta<TarifaResponseDto>.Ok(Mapear(tarifa));
    }

    public async Task<Respuesta<TarifaResponseDto>> CrearAsync(TarifaRequestDto dto)
    {
        if (!await _tipoVehiculoRepositorio.ExisteAsync(dto.TipoVehiculoId))
            throw new ExcepcionNegocio($"El tipo de vehículo con id {dto.TipoVehiculoId} no existe.");

        var tarifa = new Tarifa
        {
            TipoVehiculoId = dto.TipoVehiculoId,
            Descripcion = dto.Descripcion,
            MontoHora = dto.MontoHora,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        tarifa = await _repositorio.CrearAsync(tarifa);
        var creada = await _repositorio.ObtenerPorIdAsync(tarifa.TarifaId);
        return Respuesta<TarifaResponseDto>.Ok(Mapear(creada!), "Tarifa creada correctamente.");
    }

    public async Task<Respuesta<TarifaResponseDto>> ActualizarAsync(int id, TarifaRequestDto dto)
    {
        var tarifa = await _repositorio.ObtenerPorIdAsync(id);
        if (tarifa is null)
            throw new ExcepcionNoEncontrado($"No se encontró la tarifa con id {id}.");

        if (!await _tipoVehiculoRepositorio.ExisteAsync(dto.TipoVehiculoId))
            throw new ExcepcionNegocio($"El tipo de vehículo con id {dto.TipoVehiculoId} no existe.");

        tarifa.TipoVehiculoId = dto.TipoVehiculoId;
        tarifa.Descripcion = dto.Descripcion;
        tarifa.MontoHora = dto.MontoHora;
        tarifa.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(tarifa);
        var actualizada = await _repositorio.ObtenerPorIdAsync(id);
        return Respuesta<TarifaResponseDto>.Ok(Mapear(actualizada!), "Tarifa actualizada correctamente.");
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id)
    {
        if (!await _repositorio.ExisteAsync(id))
            throw new ExcepcionNoEncontrado($"No se encontró la tarifa con id {id}.");

        await _repositorio.EliminarAsync(id);
        return Respuesta<bool>.Ok(true, "Tarifa desactivada correctamente.");
    }
}
