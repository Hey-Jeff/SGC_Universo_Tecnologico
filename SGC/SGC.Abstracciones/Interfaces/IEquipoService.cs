using SGC.Abstracciones.DTOs;

namespace SGC.Abstracciones.Interfaces;

public interface IEquipoService
{
    Task<IReadOnlyList<EquipoDto>> ListarAsync(string? filtro = null, int? clienteId = null);
    Task<EquipoDto?> ObtenerAsync(int id);
    Task<EquipoFichaDto?> ObtenerFichaAsync(int id, string? periodoFiltro = null);
    Task<IReadOnlyList<ModeloEquipoDto>> ListarModelosAsync();
    Task<ResultadoOperacion> CrearAsync(EquipoCrearDto dto, int usuarioActualId);
    Task<ResultadoOperacion> EditarAsync(EquipoEditarDto dto, int usuarioActualId);
    Task<ResultadoOperacion> CambiarEstadoAsync(int id, string nuevoEstado, int usuarioActualId);
    Task<ResultadoOperacion> RegistrarLecturaAsync(LecturaMensualCrearDto dto, int usuarioActualId);
    Task<IReadOnlyList<LecturaMensualDto>> ListarLecturasAsync(int equipoId, string? periodo = null);
}
