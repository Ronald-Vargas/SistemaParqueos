using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.InterfazLN;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TiposVehiculoController : ControllerBase
{
    private readonly ITipoVehiculoService _servicio;

    public TiposVehiculoController(ITipoVehiculoService servicio)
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
    public async Task<IActionResult> Crear([FromBody] TipoVehiculoRequestDto dto)
    {
        var respuesta = await _servicio.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = respuesta.Datos!.TipoVehiculoId }, respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] TipoVehiculoRequestDto dto)
    {
        return Ok(await _servicio.ActualizarAsync(id, dto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        return Ok(await _servicio.EliminarAsync(id));
    }
}
