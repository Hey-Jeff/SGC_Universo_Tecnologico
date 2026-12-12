using Microsoft.EntityFrameworkCore;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.AccesoADatos.Repositorios;

public class ServicioTecnicoRepositorio : IServicioTecnicoRepositorio
{
    private readonly SgcDbContext _db;

    public ServicioTecnicoRepositorio(SgcDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<SolicitudServicio>> ObtenerSolicitudesAsync(string? estado = null)
    {
        var query = _db.SolicitudesServicio
            .AsNoTracking()
            .Include(s => s.Cliente)
            .Include(s => s.Equipo).ThenInclude(e => e.ModeloEquipo)
            .Include(s => s.TecnicoAsignado)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(s => s.Estado == estado.Trim());

        return await query.OrderByDescending(s => s.Id).ToListAsync();
    }

    public Task<SolicitudServicio?> ObtenerSolicitudPorIdAsync(int id) =>
        _db.SolicitudesServicio
            .Include(s => s.Cliente)
            .Include(s => s.Equipo).ThenInclude(e => e.ModeloEquipo)
            .Include(s => s.TecnicoAsignado)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task AgregarSolicitudAsync(SolicitudServicio solicitud)
    {
        _db.SolicitudesServicio.Add(solicitud);
        await _db.SaveChangesAsync();
    }

    public async Task ActualizarSolicitudAsync(SolicitudServicio solicitud)
    {
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<OrdenTrabajo>> ObtenerOrdenesAsync(int? equipoId = null)
    {
        var query = _db.OrdenesTrabajo
            .AsNoTracking()
            .Include(o => o.Responsable)
            .Include(o => o.SolicitudServicio).ThenInclude(s => s.Cliente)
            .Include(o => o.SolicitudServicio).ThenInclude(s => s.Equipo).ThenInclude(e => e.ModeloEquipo)
            .Include(o => o.RepuestosUtilizados).ThenInclude(r => r.Articulo)
            .AsQueryable();

        if (equipoId.HasValue)
            query = query.Where(o => o.SolicitudServicio.EquipoId == equipoId.Value);

        return await query.OrderByDescending(o => o.Id).ToListAsync();
    }

    public Task<OrdenTrabajo?> ObtenerOrdenPorIdAsync(int id) =>
        _db.OrdenesTrabajo
            .Include(o => o.Responsable)
            .Include(o => o.SolicitudServicio).ThenInclude(s => s.Cliente)
            .Include(o => o.SolicitudServicio).ThenInclude(s => s.Equipo).ThenInclude(e => e.ModeloEquipo)
            .Include(o => o.RepuestosUtilizados).ThenInclude(r => r.Articulo)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task AgregarOrdenAsync(OrdenTrabajo orden)
    {
        _db.OrdenesTrabajo.Add(orden);
        await _db.SaveChangesAsync();
    }

    public async Task ActualizarOrdenAsync(OrdenTrabajo orden)
    {
        await _db.SaveChangesAsync();
    }
}
