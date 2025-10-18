using GestionesHuacales.Models;
using GestionesHuacales.Service;
using GestionHuacales.API9.DTO;
using Microsoft.AspNetCore.Mvc;

namespace GestionHuacales.API9.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EntradaHuacalesController : ControllerBase
{
    private readonly EntradasHuacalesService _entradaHuacalesServices;

    public EntradaHuacalesController(EntradasHuacalesService entradaHuacalesServices)
    {
        _entradaHuacalesServices = entradaHuacalesServices;
    }

    // GET: api/<EntradaHuacalesController>
    [HttpGet]
    public async Task<EntradaHuacalesDto[]> Get()
    {
        return await _entradaHuacalesServices.Listar(h => true);
    }

    // GET api/<EntradaHuacalesController>/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EntradaHuacalesDto>> Get(int id)
    {
        var entrada = await _entradaHuacalesServices.Buscar(id);

        if (entrada == null)
            return NotFound();

        var dto = new EntradaHuacalesDto
        {
            NombreCliente = entrada.NombreCliente,
            Huacales = entrada.EntradaHuacalesDetalles
                .Select(d => new EntradaHuacalesDetalleDto
                {
                    TipoId = d.TipoId,
                    Cantidad = d.Cantidad,
                    Precio = d.Precio
                })
                .ToArray()
        };

        return dto; // Devuelve directamente el DTO sin Ok()
    }

    // POST api/<EntradaHuacalesController>
    [HttpPost]
    public async Task Post([FromBody] EntradaHuacalesDto entradaHuacales)
    {
        var huacales = new EntradasHuacales
        {
            Fecha = DateTime.Now,
            NombreCliente = entradaHuacales.NombreCliente,
            EntradaHuacalesDetalles = entradaHuacales.Huacales.Select(h => new EntradasHuacalesDetalles
            {
                TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio
            }).ToArray()
        };

        await _entradaHuacalesServices.Guardar(huacales);
    }

    // PUT api/<EntradaHuacalesController>/5
    [HttpPut("{id}")]
    public async Task Put(int id, [FromBody] EntradaHuacalesDto entradaHuacales)
    {
        var huacales = new EntradasHuacales
        {
            EntradaId = id,
            Fecha = DateTime.Now,
            NombreCliente = entradaHuacales.NombreCliente,
            EntradaHuacalesDetalles = entradaHuacales.Huacales.Select(h => new EntradasHuacalesDetalles
            {
                TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio
            }).ToArray()
        };

        await _entradaHuacalesServices.Modificar(huacales);
    }

    // DELETE api/<EntradaHuacalesController>/5
    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await _entradaHuacalesServices.Eliminar(id);
    }
}