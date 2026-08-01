using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.InterfazLN;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngresosController : ControllerBase
{
    private readonly IIngresoVehiculoService _servicio;

    public IngresosController(IIngresoVehiculoService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _servicio.ObtenerTodosAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        return Ok(await _servicio.ObtenerPorIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> RegistrarIngreso([FromBody] IngresoRegistrarDto dto)
    {
        var respuesta = await _servicio.RegistrarIngresoAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = respuesta.Datos!.IngresoId }, respuesta);
    }

    [HttpPut("{id:int}/salida")]
    public async Task<IActionResult> RegistrarSalida(int id)
    {
        return Ok(await _servicio.RegistrarSalidaAsync(id));
    }
}
