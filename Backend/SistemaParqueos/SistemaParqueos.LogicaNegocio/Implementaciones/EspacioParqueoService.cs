using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class EspacioParqueoService : IEspacioParqueoService
{
    private readonly IEspacioParqueoRepository _repositorio;
    private readonly IParqueoRepository _parqueoRepositorio;

    public EspacioParqueoService(IEspacioParqueoRepository repositorio, IParqueoRepository parqueoRepositorio)
    {
        _repositorio = repositorio;
        _parqueoRepositorio = parqueoRepositorio;
    }

    private static EspacioParqueoResponseDto Mapear(EspacioParqueo e) => new()
    {
        EspacioId = e.EspacioId,
        ParqueoId = e.ParqueoId,
        NombreParqueo = e.Parqueo?.NombreParqueo,
        NumeroEspacio = e.NumeroEspacio,
        Disponible = e.Disponible,
        Activo = e.Activo
    };

    public async Task<Respuesta<IEnumerable<EspacioParqueoResponseDto>>> ObtenerTodosAsync()
    {
        var espacios = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<EspacioParqueoResponseDto>>.Ok(espacios.Select(Mapear));
    }

    public async Task<Respuesta<EspacioParqueoResponseDto>> ObtenerPorIdAsync(int id)
    {
        var espacio = await _repositorio.ObtenerPorIdAsync(id);
        if (espacio is null)
            throw new ExcepcionNoEncontrado($"No se encontró el espacio con id {id}.");

        return Respuesta<EspacioParqueoResponseDto>.Ok(Mapear(espacio));
    }

    public async Task<Respuesta<EspacioParqueoResponseDto>> CrearAsync(EspacioParqueoRequestDto dto)
    {
        if (!await _parqueoRepositorio.ExisteAsync(dto.ParqueoId))
            throw new ExcepcionNegocio($"El parqueo con id {dto.ParqueoId} no existe.");

        if (await _repositorio.ExisteNumeroEnParqueoAsync(dto.ParqueoId, dto.NumeroEspacio))
            throw new ExcepcionNegocio($"El espacio '{dto.NumeroEspacio}' ya existe en este parqueo.");

        var espacio = new EspacioParqueo
        {
            ParqueoId = dto.ParqueoId,
            NumeroEspacio = dto.NumeroEspacio,
            Disponible = true,
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        espacio = await _repositorio.CrearAsync(espacio);
        var creado = await _repositorio.ObtenerPorIdAsync(espacio.EspacioId);
        return Respuesta<EspacioParqueoResponseDto>.Ok(Mapear(creado!), "Espacio creado correctamente.");
    }

    public async Task<Respuesta<EspacioParqueoResponseDto>> ActualizarAsync(int id, EspacioParqueoRequestDto dto)
    {
        var espacio = await _repositorio.ObtenerPorIdAsync(id);
        if (espacio is null)
            throw new ExcepcionNoEncontrado($"No se encontró el espacio con id {id}.");

        if (!await _parqueoRepositorio.ExisteAsync(dto.ParqueoId))
            throw new ExcepcionNegocio($"El parqueo con id {dto.ParqueoId} no existe.");

        if (await _repositorio.ExisteNumeroEnParqueoAsync(dto.ParqueoId, dto.NumeroEspacio, id))
            throw new ExcepcionNegocio($"El espacio '{dto.NumeroEspacio}' ya existe en este parqueo.");

        espacio.ParqueoId = dto.ParqueoId;
        espacio.NumeroEspacio = dto.NumeroEspacio;
        espacio.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(espacio);
        var actualizado = await _repositorio.ObtenerPorIdAsync(id);
        return Respuesta<EspacioParqueoResponseDto>.Ok(Mapear(actualizado!), "Espacio actualizado correctamente.");
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id)
    {
        if (!await _repositorio.ExisteAsync(id))
            throw new ExcepcionNoEncontrado($"No se encontró el espacio con id {id}.");

        await _repositorio.EliminarAsync(id);
        return Respuesta<bool>.Ok(true, "Espacio desactivado correctamente.");
    }
}
