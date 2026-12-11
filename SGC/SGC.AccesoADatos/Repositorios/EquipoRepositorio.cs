using Microsoft.EntityFrameworkCore;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.AccesoADatos.Repositorios;

public class EquipoRepositorio : IEquipoRepositorio
{
    private readonly SgcDbContext _db;

    public EquipoRepositorio(SgcDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Equipo>> ObtenerTodosAsync(string? filtro = null, int? clienteId = null)
    {
        var query = _db.Equipos
            .AsNoTracking()
            .Include(e => e.Cliente)
            .Include(e => e.ModeloEquipo)
            .AsQueryable();

        if (clienteId.HasValue)
        {
            query = query.Where(e => e.ClienteId == clienteId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(e =>
                (e.Serie != null && e.Serie.ToLower().Contains(texto)) ||
                e.Ubicacion.ToLower().Contains(texto) ||
                e.ModeloEquipo.Modelo.ToLower().Contains(texto) ||
                e.Cliente.NombreCompleto.ToLower().Contains(texto));
        }

        return await query.OrderByDescending(e => e.Id).ToListAsync();
    }

    public Task<Equipo?> ObtenerPorIdAsync(int id) =>
        _db.Equipos
            .Include(e => e.Cliente)
            .Include(e => e.ModeloEquipo)
            .FirstOrDefaultAsync(e => e.Id == id);

    public Task<bool> ExisteSerieAsync(string serie, int? excluirId = null)
    {
        var normalizada = serie.Trim().ToUpperInvariant();
        return _db.Equipos.AnyAsync(e =>
            e.Serie != null && e.Serie == normalizada && (excluirId == null || e.Id != excluirId));
    }

    public async Task<IReadOnlyList<ModeloEquipo>> ObtenerModelosActivosAsync() =>
        await _db.ModelosEquipo.AsNoTracking().Where(m => m.Activo).OrderBy(m => m.Marca).ThenBy(m => m.Modelo).ToListAsync();

    public async Task AgregarAsync(Equipo equipo)
    {
        _db.Equipos.Add(equipo);
        await _db.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Equipo equipo)
    {
        await _db.SaveChangesAsync();
    }
}

public class LecturaMensualRepositorio : ILecturaMensualRepositorio
{
    private readonly SgcDbContext _db;

    public LecturaMensualRepositorio(SgcDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<LecturaMensual>> ObtenerPorEquipoAsync(int equipoId, string? periodo = null)
    {
        var query = _db.LecturasMensuales
            .AsNoTracking()
            .Include(l => l.Equipo).ThenInclude(e => e.ModeloEquipo)
            .Include(l => l.Equipo).ThenInclude(e => e.Cliente)
            .Include(l => l.UsuarioRegistro)
            .Where(l => l.EquipoId == equipoId);

        if (!string.IsNullOrWhiteSpace(periodo))
        {
            var p = periodo.Trim();
            query = query.Where(l => l.Periodo == p);
        }

        return await query.OrderByDescending(l => l.Periodo).ThenByDescending(l => l.Id).ToListAsync();
    }

    public Task<LecturaMensual?> ObtenerUltimaLecturaAsync(int equipoId) =>
        _db.LecturasMensuales
            .AsNoTracking()
            .Where(l => l.EquipoId == equipoId)
            .OrderByDescending(l => l.Periodo)
            .ThenByDescending(l => l.ValorContador)
            .FirstOrDefaultAsync();

    public Task<bool> ExistePeriodoAsync(int equipoId, string periodo) =>
        _db.LecturasMensuales.AnyAsync(l => l.EquipoId == equipoId && l.Periodo == periodo.Trim());

    public async Task AgregarAsync(LecturaMensual lectura)
    {
        _db.LecturasMensuales.Add(lectura);
        await _db.SaveChangesAsync();
    }
}
