using Microsoft.EntityFrameworkCore;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.AccesoADatos.Repositorios;

public class ArticuloRepositorio : IArticuloRepositorio
{
    private readonly SgcDbContext _db;

    public ArticuloRepositorio(SgcDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Articulo>> ObtenerTodosAsync(string? filtro = null, bool soloActivos = false)
    {
        var query = _db.Articulos
            .AsNoTracking()
            .Include(a => a.Compatibilidades)
                .ThenInclude(c => c.ModeloEquipo)
            .AsQueryable();

        if (soloActivos)
            query = query.Where(a => a.Activo);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToLower();
            query = query.Where(a =>
                a.Codigo.ToLower().Contains(texto) ||
                a.Descripcion.ToLower().Contains(texto) ||
                a.Tipo.ToLower().Contains(texto));
        }

        return await query.OrderBy(a => a.Codigo).ToListAsync();
    }

    public Task<Articulo?> ObtenerPorIdAsync(int id) =>
        _db.Articulos
            .Include(a => a.Compatibilidades)
                .ThenInclude(c => c.ModeloEquipo)
            .FirstOrDefaultAsync(a => a.Id == id);

    public Task<bool> ExisteCodigoAsync(string codigo, int? excluirId = null)
    {
        var norm = codigo.Trim().ToUpperInvariant();
        return _db.Articulos.AnyAsync(a => a.Codigo == norm && (excluirId == null || a.Id != excluirId));
    }

    public async Task AgregarAsync(Articulo articulo)
    {
        _db.Articulos.Add(articulo);
        await _db.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Articulo articulo)
    {
        await _db.SaveChangesAsync();
    }
}

public class MovimientoInventarioRepositorio : IMovimientoInventarioRepositorio
{
    private readonly SgcDbContext _db;

    public MovimientoInventarioRepositorio(SgcDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<MovimientoInventario>> ObtenerRecientesAsync(int? articuloId = null, int limite = 100)
    {
        var query = _db.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Articulo)
            .Include(m => m.Usuario)
            .AsQueryable();

        if (articuloId.HasValue)
            query = query.Where(m => m.ArticuloId == articuloId.Value);

        return await query.OrderByDescending(m => m.Fecha).Take(limite).ToListAsync();
    }

    public async Task AgregarAsync(MovimientoInventario movimiento)
    {
        _db.MovimientosInventario.Add(movimiento);
        await _db.SaveChangesAsync();
    }
}
