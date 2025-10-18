using GestionesHuacales.Models;
using GestionesHuacales.Service;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GestionHuacales.API9.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TipoHuacalesController(TiposHuacalesService tiposHuacalesService) : ControllerBase
{
    // GET: api/<TipoHuacalesController>
    [HttpGet]
    public async Task<TiposHuacales[]> Get()
    {
        return await tiposHuacalesService.Listar(t => true);
    }

    // GET api/<TipoHuacalesController>/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TiposHuacales>> Get(int id)
    {
        var tipo = await tiposHuacalesService.Buscar(id);

        if (tipo == null)
            return NotFound();

        return tipo;
    }

    // POST api/<TipoHuacalesController>
    [HttpPost]
    public async Task Post([FromBody] TiposHuacales tipoHuacales)
    {
        await tiposHuacalesService.Guardar(tipoHuacales);
    }

    // PUT api/<TipoHuacalesController>/5
    [HttpPut("{id}")]
    public async Task Put(int id, [FromBody] TiposHuacales tipoHuacales)
    {
        tipoHuacales.TipoId = id;
        await tiposHuacalesService.Modificar(tipoHuacales);
    }

    // DELETE api/<TipoHuacalesController>/5
    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await tiposHuacalesService.Eliminar(id);
    }
}
