using Microsoft.EntityFrameworkCore;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.AccesoADatos.Repositorios;

public class ComercialRepositorio : IComercialRepositorio
{
    private readonly SgcDbContext _db;

    public ComercialRepositorio(SgcDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Cotizacion>> ObtenerCotizacionesAsync(string? estado = null)
    {
        var query = _db.Cotizaciones
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Detalles)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(c => c.Estado == estado.Trim());

        return await query.OrderByDescending(c => c.Id).ToListAsync();
    }

    public Task<Cotizacion?> ObtenerCotizacionPorIdAsync(int id) =>
        _db.Cotizaciones.Include(c => c.Cliente).Include(c => c.Detalles).FirstOrDefaultAsync(c => c.Id == id);

    public async Task AgregarCotizacionAsync(Cotizacion cotizacion)
    {
        _db.Cotizaciones.Add(cotizacion);
        await _db.SaveChangesAsync();
    }

    public async Task ActualizarCotizacionAsync(Cotizacion cotizacion)
    {
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<OperacionComercial>> ObtenerOperacionesAsync(string? tipo = null)
    {
        var query = _db.OperacionesComerciales
            .AsNoTracking()
            .Include(o => o.Cliente)
            .Include(o => o.Equipo).ThenInclude(e => e!.ModeloEquipo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(o => o.TipoOperacion == tipo.Trim());

        return await query.OrderByDescending(o => o.FechaOperacion).ThenByDescending(o => o.Id).ToListAsync();
    }

    public async Task AgregarOperacionAsync(OperacionComercial operacion)
    {
        _db.OperacionesComerciales.Add(operacion);
        await _db.SaveChangesAsync();
    }
}
