using System.Linq.Expressions;
using GestionesHuacales.DAL;
using GestionesHuacales.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionesHuacales.Service;

public class TiposHuacalesService
{
    private readonly Contexto _contexto;

    public TiposHuacalesService(Contexto contexto)
    {
        _contexto = contexto;
    }

    public async Task<TiposHuacales?> Buscar(int id)
    {
        return await _contexto.TiposHuacales
            .Include(t => t.EntradasHuacalesDetalles)
            .FirstOrDefaultAsync(t => t.TipoId == id);
    }

    public async Task<bool> Existe(int id)
    {
        return await _contexto.TiposHuacales.AnyAsync(t => t.TipoId == id);
    }

    public async Task<bool> Guardar(TiposHuacales tipo)
    {
        if (!await Existe(tipo.TipoId))
        {
            return await Insertar(tipo);
        }
        else
        {
            return await Modificar(tipo);
        }
    }

    private async Task<bool> Insertar(TiposHuacales tipo)
    {
        _contexto.TiposHuacales.Add(tipo);
        return await _contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Modificar(TiposHuacales tipo)
    {
        _contexto.TiposHuacales.Update(tipo);
        return await _contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Eliminar(int id)
    {
        var tipo = await _contexto.TiposHuacales
            .Include(t => t.EntradasHuacalesDetalles)
            .FirstOrDefaultAsync(t => t.TipoId == id);

        if (tipo == null)
            return false;

        _contexto.EntradasHuacalesDetalles.RemoveRange(tipo.EntradasHuacalesDetalles);
        _contexto.TiposHuacales.Remove(tipo);

        return await _contexto.SaveChangesAsync() > 0;
    }

    public async Task<List<TiposHuacales>> GetList(Expression<Func<TiposHuacales, bool>> criterio)
    {
        return await _contexto.TiposHuacales
            .Include(t => t.EntradasHuacalesDetalles)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<TiposHuacales[]> Listar(Expression<Func<TiposHuacales, bool>> criterio)
    {
        return await _contexto.TiposHuacales
            .Where(criterio)
            .ToArrayAsync();
    }
}
