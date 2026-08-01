using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class FacturaService : IFacturaService
{
    private readonly IFacturaRepository _repositorio;

    public FacturaService(IFacturaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    private static FacturaResponseDto Mapear(Factura f) => new()
    {
        FacturaId = f.FacturaId,
        IngresoId = f.IngresoId,
        Placa = f.IngresoVehiculo?.Vehiculo?.Placa,
        ClienteNombre = f.IngresoVehiculo?.Vehiculo?.Cliente is null
            ? null
            : $"{f.IngresoVehiculo.Vehiculo.Cliente.Nombre} {f.IngresoVehiculo.Vehiculo.Cliente.Apellidos}",
        FechaFactura = f.FechaFactura,
        HorasCobradas = f.HorasCobradas,
        MontoTotal = f.MontoTotal
    };

    public async Task<Respuesta<IEnumerable<FacturaResponseDto>>> ObtenerTodosAsync()
    {
        var facturas = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<FacturaResponseDto>>.Ok(facturas.Select(Mapear));
    }

    public async Task<Respuesta<FacturaResponseDto>> ObtenerPorIdAsync(int id)
    {
        var factura = await _repositorio.ObtenerPorIdAsync(id);
        if (factura is null)
            throw new ExcepcionNoEncontrado($"No se encontró la factura con id {id}.");

        return Respuesta<FacturaResponseDto>.Ok(Mapear(factura));
    }

    public async Task<Respuesta<FacturaResponseDto>> ActualizarAsync(int id, FacturaRequestDto dto)
    {
        var factura = await _repositorio.ObtenerPorIdAsync(id);
        if (factura is null)
            throw new ExcepcionNoEncontrado($"No se encontró la factura con id {id}.");

        if (dto.MontoTotal < 0)
            throw new ExcepcionNegocio("El monto total no puede ser negativo.");

        factura.HorasCobradas = dto.HorasCobradas;
        factura.MontoTotal = dto.MontoTotal;
        factura.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ActualizarAsync(factura);
        var actualizada = await _repositorio.ObtenerPorIdAsync(id);
        return Respuesta<FacturaResponseDto>.Ok(Mapear(actualizada!), "Factura actualizada correctamente.");
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id)
    {
        if (!await _repositorio.ExisteAsync(id))
            throw new ExcepcionNoEncontrado($"No se encontró la factura con id {id}.");

        await _repositorio.EliminarAsync(id);
        return Respuesta<bool>.Ok(true, "Factura eliminada correctamente.");
    }
}
