using System.Linq.Expressions;
using GestionesHuacales.DAL;
using GestionesHuacales.Models;
using GestionHuacales.API9.DTO;
using Microsoft.EntityFrameworkCore;

namespace GestionesHuacales.Service;

public class EntradasHuacalesService
{
    private readonly Contexto _contexto;

    public EntradasHuacalesService(Contexto contexto)
    {
        _contexto = contexto;
    }

    public async Task<bool> Existe(int entradaId)
    {
        return await _contexto.EntradasHuacales
            .AnyAsync(e => e.EntradaId == entradaId);
    }

    public async Task<bool> Insertar(EntradasHuacales entrada)
    {
        _contexto.EntradasHuacales.Add(entrada);
        await AfectarEntradaDetalle(entrada.EntradaHuacalesDetalles.ToArray(), TipoOperacion.Suma);
        return await _contexto.SaveChangesAsync() > 0;
    }

    private async Task AfectarEntradaDetalle(EntradasHuacalesDetalles[] detalle, TipoOperacion tipoOperacion)
    {
        if (detalle == null || detalle.Length == 0)
            return;

        foreach (var item in detalle)
        {
            var tipoHuacal = await _contexto.TiposHuacales
                .SingleAsync(t => t.TipoId == item.TipoId);

            if (tipoOperacion == TipoOperacion.Suma)
                tipoHuacal.Existencia += item.Cantidad;
            else if (tipoOperacion == TipoOperacion.Resta)
                tipoHuacal.Existencia -= item.Cantidad;
        }

        await _contexto.SaveChangesAsync();
    }

    public async Task<bool> Modificar(EntradasHuacales entradasHuacales)
    {
        var entradaAnterior = await _contexto.EntradasHuacales
            .Include(e => e.EntradaHuacalesDetalles)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EntradaId == entradasHuacales.EntradaId);

        if (entradaAnterior == null)
            return false;

        await AfectarEntradaDetalle(entradaAnterior.EntradaHuacalesDetalles.ToArray(), TipoOperacion.Resta);
        await AfectarEntradaDetalle(entradasHuacales.EntradaHuacalesDetalles.ToArray(), TipoOperacion.Suma);

        _contexto.EntradasHuacales.Update(entradasHuacales);
        return await _contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Guardar(EntradasHuacales entrada)
        => !await Existe(entrada.EntradaId)
            ? await Insertar(entrada)
            : await Modificar(entrada);

    public async Task<EntradasHuacales?> Buscar(int entradaId)
    {
        return await _contexto.EntradasHuacales
            .Include(e => e.EntradaHuacalesDetalles)
                .ThenInclude(d => d.TipoHuacales)
            .FirstOrDefaultAsync(e => e.EntradaId == entradaId);
    }

    public async Task<bool> Eliminar(int idEntrada)
    {
        var entrada = await _contexto.EntradasHuacales
            .Include(e => e.EntradaHuacalesDetalles)
            .FirstOrDefaultAsync(e => e.EntradaId == idEntrada);

        if (entrada == null)
            return false;

        await AfectarEntradaDetalle(entrada.EntradaHuacalesDetalles.ToArray(), TipoOperacion.Resta);
        _contexto.EntradasHuacalesDetalles.RemoveRange(entrada.EntradaHuacalesDetalles);
        _contexto.EntradasHuacales.Remove(entrada);

        return await _contexto.SaveChangesAsync() > 0;
    }

    public async Task<List<EntradasHuacales>> GetList(Expression<Func<EntradasHuacales, bool>> criterio)
    {
        return await _contexto.EntradasHuacales
            .Include(d => d.EntradaHuacalesDetalles)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public enum TipoOperacion { Suma = 1, Resta = 2 }

    public async Task<EntradaHuacalesDto[]> Listar(Expression<Func<EntradasHuacales, bool>> criterio)
    {
        return await _contexto.EntradasHuacales
            .Where(criterio)
            .Select(h => new EntradaHuacalesDto
            {
                NombreCliente = h.NombreCliente
            })
            .ToArrayAsync();
    }
}
