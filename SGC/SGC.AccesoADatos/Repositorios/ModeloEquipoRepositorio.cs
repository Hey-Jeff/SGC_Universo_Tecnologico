using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.AccesoADatos.Repositorios;

public sealed class ModeloEquipoRepositorio : IModeloEquipoRepositorio
{
    private readonly SgcDbContext _db;
    public ModeloEquipoRepositorio(SgcDbContext db) => _db = db;

    public async Task<IReadOnlyList<ModeloEquipoGestionDto>> ListarAsync(string? filtro, bool? activo)
    {
        var query = _db.ModelosEquipo.AsNoTracking().AsQueryable();
        if (activo.HasValue) query = query.Where(x => x.Activo == activo.Value);
        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var texto = filtro.Trim().ToUpperInvariant();
            query = query.Where(x => x.Marca.ToUpper().Contains(texto) || x.Modelo.ToUpper().Contains(texto));
        }
        return await query.OrderBy(x => x.Marca).ThenBy(x => x.Modelo)
            .Select(x => new ModeloEquipoGestionDto
            {
                Id = x.Id, Marca = x.Marca, Modelo = x.Modelo, Activo = x.Activo,
                CantidadEquipos = x.Equipos.Count
            }).ToListAsync();
    }

    public Task<ModeloEquipo?> ObtenerAsync(int id) => _db.ModelosEquipo.FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> ExisteAsync(string marca, string modelo, int? excluirId = null)
    {
        var m = marca.ToUpperInvariant();
        var n = modelo.ToUpperInvariant();
        return _db.ModelosEquipo.AnyAsync(x => x.Marca.ToUpper() == m && x.Modelo.ToUpper() == n
            && (!excluirId.HasValue || x.Id != excluirId.Value));
    }

    public async Task<bool> AgregarAsync(ModeloEquipo modelo)
    {
        _db.ModelosEquipo.Add(modelo);
        return await GuardarAsync();
    }

    public async Task<bool> GuardarAsync()
    {
        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627))
        {
            return false;
        }
    }
}
