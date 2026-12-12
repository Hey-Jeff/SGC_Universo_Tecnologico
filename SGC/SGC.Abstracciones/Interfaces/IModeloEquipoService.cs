using SGC.Abstracciones.DTOs;

namespace SGC.Abstracciones.Interfaces;

public interface IModeloEquipoService
{
    Task<IReadOnlyList<ModeloEquipoGestionDto>> ListarAsync(string? filtro, bool? activo);
    Task<ModeloEquipoFormularioDto?> ObtenerAsync(int id);
    Task<ResultadoOperacion> CrearAsync(ModeloEquipoFormularioDto dto, int usuarioId);
    Task<ResultadoOperacion> EditarAsync(ModeloEquipoFormularioDto dto, int usuarioId);
    Task<ResultadoOperacion> CambiarEstadoAsync(int id, bool activo, int usuarioId);
}
