using SGC.Abstracciones.Entidades;

namespace SGC.Abstracciones.Interfaces;

public interface IArticuloRepositorio
{
    Task<IReadOnlyList<Articulo>> ObtenerTodosAsync(string? filtro = null, bool soloActivos = false);
    Task<Articulo?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteCodigoAsync(string codigo, int? excluirId = null);
    Task AgregarAsync(Articulo articulo);
    Task ActualizarAsync(Articulo articulo);
}

public interface IMovimientoInventarioRepositorio
{
    Task<IReadOnlyList<MovimientoInventario>> ObtenerRecientesAsync(int? articuloId = null, int limite = 100);
    Task AgregarAsync(MovimientoInventario movimiento);
}
