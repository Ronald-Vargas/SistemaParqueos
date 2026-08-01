using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class ParqueoService : IParqueoService
{
    private readonly IParqueoRepository _repositorio;

    public ParqueoService(IParqueoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    private static ParqueoResponseDto Mapear(Parqueo p) => new()
    {
        ParqueoId = p.ParqueoId,
        NombreParqueo = p.NombreParqueo,
        Direccion = p.Direccion,
        Telefono = p.Telefono,
        CapacidadTotal = p.CapacidadTotal,
        Activo = p.Activo,
        EspaciosTotales = p.EspaciosParqueo.Count,
        EspaciosDisponibles = p.EspaciosParqueo.Count(e => e.Disponible && e.Activo)
    };

    public async Task<Respuesta<IEnumerable<ParqueoResponseDto>>> ObtenerTodosAsync()
    {
        var parqueos = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<ParqueoResponseDto>>.Ok(parqueos.Select(Mapear));
    }

    public async Task<Respuesta<ParqueoResponseDto>> ObtenerPorIdAsync(int id)
    {
        var parqueo = await _repositorio.ObtenerPorIdAsync(id);
        if (parqueo is null)
            throw new ExcepcionNoEncontrado($"No se encontró el parqueo con id {id}.");

        return Respuesta<ParqueoResponseDto>.Ok(Mapear(parqueo));
    }

    public async Task<Respuesta<ParqueoResponseDto>> CrearAsync(ParqueoRequestDto dto)
    {
        var parqueo = new Parqueo
        {
            NombreParqueo = dto.NombreParqueo,
            Direccion = dto.Direccion,
            Telefono = dto.Telefono,
            CapacidadTotal = dto.CapacidadTotal,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        parqueo = await _repositorio.CrearAsync(parqueo);
        return Respuesta<ParqueoResponseDto>.Ok(Mapear(parqueo), "Parqueo creado correctamente.");
    }

    public async Task<Respuesta<ParqueoResponseDto>> ActualizarAsync(int id, ParqueoRequestDto dto)
    {
        var parqueo = await _repositorio.ObtenerPorIdAsync(id);
        if (parqueo is null)
            throw new ExcepcionNoEncontrado($"No se encontró el parqueo con id {id}.");

        parqueo.NombreParqueo = dto.NombreParqueo;
        parqueo.Direccion = dto.Direccion;
        parqueo.Telefono = dto.Telefono;
        parqueo.CapacidadTotal = dto.CapacidadTotal;
        parqueo.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(parqueo);
        return Respuesta<ParqueoResponseDto>.Ok(Mapear(parqueo), "Parqueo actualizado correctamente.");
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id)
    {
        if (!await _repositorio.ExisteAsync(id))
            throw new ExcepcionNoEncontrado($"No se encontró el parqueo con id {id}.");

        await _repositorio.EliminarAsync(id);
        return Respuesta<bool>.Ok(true, "Parqueo desactivado correctamente.");
    }
}
