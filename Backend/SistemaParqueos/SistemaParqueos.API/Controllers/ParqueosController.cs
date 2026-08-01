using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.InterfazLN;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParqueosController : ControllerBase
{
    private readonly IParqueoService _servicio;

    public ParqueosController(IParqueoService servicio)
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
    public async Task<IActionResult> Crear([FromBody] ParqueoRequestDto dto)
    {
        var respuesta = await _servicio.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = respuesta.Datos!.ParqueoId }, respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ParqueoRequestDto dto)
    {
        return Ok(await _servicio.ActualizarAsync(id, dto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        return Ok(await _servicio.EliminarAsync(id));
    }
}
