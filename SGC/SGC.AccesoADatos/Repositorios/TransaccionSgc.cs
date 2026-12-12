using Microsoft.EntityFrameworkCore;
using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Interfaces;

namespace SGC.AccesoADatos.Repositorios;

public sealed class TransaccionSgc : ITransaccionSgc
{
    private readonly SgcDbContext _db;
    public TransaccionSgc(SgcDbContext db) => _db = db;

    public async Task<ResultadoOperacion> EjecutarAsync(Func<Task<ResultadoOperacion>> operacion)
    {
        // Los servicios anidados comparten el DbContext scoped y la transacción exterior.
        if (_db.Database.CurrentTransaction is not null)
            return await operacion();

        await using var transaccion = await _db.Database.BeginTransactionAsync();
        try
        {
            var resultado = await operacion();
            if (resultado.Exito)
                await transaccion.CommitAsync();
            else
            {
                await transaccion.RollbackAsync();
                _db.ChangeTracker.Clear();
            }
            return resultado;
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaccion.RollbackAsync();
            _db.ChangeTracker.Clear();
            return ResultadoOperacion.Fallo("Los datos cambiaron en otra operación. Actualice la página e intente nuevamente.");
        }
        catch
        {
            await transaccion.RollbackAsync();
            _db.ChangeTracker.Clear();
            throw;
        }
    }
}
