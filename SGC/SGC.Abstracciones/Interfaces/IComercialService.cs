using SGC.Abstracciones.DTOs;

namespace SGC.Abstracciones.Interfaces;

public interface IComercialService
{
    Task<IReadOnlyList<CotizacionDto>> ListarCotizacionesAsync(string? estado = null);
    Task<ResultadoOperacion> CrearCotizacionAsync(CotizacionCrearDto dto, int usuarioActualId);
    Task<ResultadoOperacion> CambiarEstadoCotizacionAsync(int id, string nuevoEstado, int usuarioActualId);

    Task<IReadOnlyList<OperacionComercialDto>> ListarOperacionesAsync(string? tipo = null);
    Task<ResultadoOperacion> RegistrarOperacionAsync(OperacionComercialCrearDto dto, int usuarioActualId);
}
