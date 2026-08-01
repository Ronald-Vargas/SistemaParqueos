using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones;

public class IngresoVehiculoService : IIngresoVehiculoService
{
    private readonly IIngresoVehiculoRepository _repositorio;
    private readonly IVehiculoRepository _vehiculoRepositorio;
    private readonly IParqueoRepository _parqueoRepositorio;
    private readonly IEspacioParqueoRepository _espacioRepositorio;
    private readonly ITarifaRepository _tarifaRepositorio;
    private readonly IFacturaRepository _facturaRepositorio;

    public IngresoVehiculoService(
        IIngresoVehiculoRepository repositorio,
        IVehiculoRepository vehiculoRepositorio,
        IParqueoRepository parqueoRepositorio,
        IEspacioParqueoRepository espacioRepositorio,
        ITarifaRepository tarifaRepositorio,
        IFacturaRepository facturaRepositorio)
    {
        _repositorio = repositorio;
        _vehiculoRepositorio = vehiculoRepositorio;
        _parqueoRepositorio = parqueoRepositorio;
        _espacioRepositorio = espacioRepositorio;
        _tarifaRepositorio = tarifaRepositorio;
        _facturaRepositorio = facturaRepositorio;
    }

    private static IngresoResponseDto Mapear(IngresoVehiculo i) => new()
    {
        IngresoId = i.IngresoId,
        VehiculoId = i.VehiculoId,
        Placa = i.Vehiculo?.Placa,
        EspacioId = i.EspacioId,
        NumeroEspacio = i.EspacioParqueo?.NumeroEspacio,
        ParqueoId = i.EspacioParqueo?.ParqueoId ?? 0,
        NombreParqueo = i.EspacioParqueo?.Parqueo?.NombreParqueo,
        FechaIngreso = i.FechaIngreso,
        FechaSalida = i.FechaSalida,
        Estado = i.Estado
    };

    public async Task<Respuesta<IEnumerable<IngresoResponseDto>>> ObtenerTodosAsync()
    {
        var ingresos = await _repositorio.ObtenerTodosAsync();
        return Respuesta<IEnumerable<IngresoResponseDto>>.Ok(ingresos.Select(Mapear));
    }

    public async Task<Respuesta<IngresoResponseDto>> ObtenerPorIdAsync(int id)
    {
        var ingreso = await _repositorio.ObtenerPorIdAsync(id);
        if (ingreso is null)
            throw new ExcepcionNoEncontrado($"No se encontró el ingreso con id {id}.");

        return Respuesta<IngresoResponseDto>.Ok(Mapear(ingreso));
    }

    public async Task<Respuesta<IngresoResponseDto>> RegistrarIngresoAsync(IngresoRegistrarDto dto)
    {
        var vehiculo = await _vehiculoRepositorio.ObtenerPorIdAsync(dto.VehiculoId);
        if (vehiculo is null)
            throw new ExcepcionNegocio($"El vehículo con id {dto.VehiculoId} no existe.");

        if (await _repositorio.ObtenerIngresoActivoPorVehiculoAsync(dto.VehiculoId) is not null)
            throw new ExcepcionNegocio($"El vehículo con placa {vehiculo.Placa} ya tiene un ingreso activo.");

        if (!await _parqueoRepositorio.ExisteAsync(dto.ParqueoId))
            throw new ExcepcionNegocio($"El parqueo con id {dto.ParqueoId} no existe.");

        var espacio = await _espacioRepositorio.ObtenerDisponibleAsync(dto.ParqueoId);
        if (espacio is null)
            throw new ExcepcionNegocio("No hay espacios disponibles en este parqueo.");

        var ingreso = new IngresoVehiculo
        {
            VehiculoId = dto.VehiculoId,
            EspacioId = espacio.EspacioId,
            FechaIngreso = DateTime.UtcNow,
            Estado = EstadoIngreso.Activo,
            CreadoEn = DateTime.UtcNow
        };

        ingreso = await _repositorio.CrearAsync(ingreso);

        espacio.Disponible = false;
        espacio.ActualizadoEn = DateTime.UtcNow;
        await _espacioRepositorio.ActualizarAsync(espacio);

        var creado = await _repositorio.ObtenerPorIdAsync(ingreso.IngresoId);
        return Respuesta<IngresoResponseDto>.Ok(Mapear(creado!), "Ingreso registrado correctamente.");
    }

    public async Task<Respuesta<FacturaResponseDto>> RegistrarSalidaAsync(int ingresoId)
    {
        var ingreso = await _repositorio.ObtenerPorIdAsync(ingresoId);
        if (ingreso is null)
            throw new ExcepcionNoEncontrado($"No se encontró el ingreso con id {ingresoId}.");

        if (ingreso.Estado != EstadoIngreso.Activo)
            throw new ExcepcionNegocio("Este ingreso ya fue finalizado.");

        var tarifa = await _tarifaRepositorio.ObtenerActivaPorTipoVehiculoAsync(ingreso.Vehiculo!.TipoVehiculoId);
        if (tarifa is null)
            throw new ExcepcionNegocio("No hay una tarifa activa configurada para el tipo de vehículo.");

        var fechaSalida = DateTime.UtcNow;
        var horas = Math.Ceiling((decimal)(fechaSalida - ingreso.FechaIngreso).TotalHours);
        if (horas < 1) horas = 1;
        var montoTotal = horas * tarifa.MontoHora;

        ingreso.FechaSalida = fechaSalida;
        ingreso.Estado = EstadoIngreso.Finalizado;
        ingreso.ActualizadoEn = fechaSalida;
        await _repositorio.ActualizarAsync(ingreso);

        var espacio = ingreso.EspacioParqueo;
        if (espacio is not null)
        {
            espacio.Disponible = true;
            espacio.ActualizadoEn = fechaSalida;
            await _espacioRepositorio.ActualizarAsync(espacio);
        }

        var factura = new Factura
        {
            IngresoId = ingreso.IngresoId,
            FechaFactura = fechaSalida,
            HorasCobradas = horas,
            MontoTotal = montoTotal,
            CreadoEn = fechaSalida
        };
        factura = await _facturaRepositorio.CrearAsync(factura);

        var facturaCreada = await _facturaRepositorio.ObtenerPorIdAsync(factura.FacturaId);
        var f = facturaCreada!;
        return Respuesta<FacturaResponseDto>.Ok(new FacturaResponseDto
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
        }, "Salida registrada y factura generada correctamente.");
    }
}
