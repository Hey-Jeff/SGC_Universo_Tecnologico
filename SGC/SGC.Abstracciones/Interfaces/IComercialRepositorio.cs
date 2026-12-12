using SGC.Abstracciones.Entidades;

namespace SGC.Abstracciones.Interfaces;

public interface IComercialRepositorio
{
    Task<IReadOnlyList<Cotizacion>> ObtenerCotizacionesAsync(string? estado = null);
    Task<Cotizacion?> ObtenerCotizacionPorIdAsync(int id);
    Task AgregarCotizacionAsync(Cotizacion cotizacion);
    Task ActualizarCotizacionAsync(Cotizacion cotizacion);

    Task<IReadOnlyList<OperacionComercial>> ObtenerOperacionesAsync(string? tipo = null);
    Task AgregarOperacionAsync(OperacionComercial operacion);
}
