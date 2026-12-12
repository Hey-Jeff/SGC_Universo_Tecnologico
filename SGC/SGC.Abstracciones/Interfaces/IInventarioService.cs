using SGC.Abstracciones.DTOs;

namespace SGC.Abstracciones.Interfaces;

public interface IInventarioService
{
    Task<IReadOnlyList<ArticuloDto>> ListarArticulosAsync(string? filtro = null, bool soloActivos = false);
    Task<ArticuloDto?> ObtenerArticuloAsync(int id);
    Task<ResultadoOperacion> CrearArticuloAsync(ArticuloCrearDto dto, int usuarioActualId);
    Task<ResultadoOperacion> EditarArticuloAsync(ArticuloEditarDto dto, int usuarioActualId);
    Task<ResultadoOperacion> InactivarArticuloAsync(int id, int usuarioActualId);
    Task<ResultadoOperacion> RegistrarMovimientoAsync(MovimientoInventarioCrearDto dto, int usuarioActualId);
    Task<IReadOnlyList<MovimientoInventarioDto>> ListarMovimientosAsync(int? articuloId = null);
}
