using SGC.Abstracciones.DTOs;

namespace SGC.Abstracciones.Interfaces;

public interface IServicioTecnicoService
{
    Task<IReadOnlyList<SolicitudServicioDto>> ListarSolicitudesAsync(string? estado = null);
    Task<ResultadoOperacion> CrearSolicitudAsync(SolicitudServicioCrearDto dto, int usuarioActualId);
    Task<ResultadoOperacion> ActualizarDiagnosticoAsync(int id, string diagnostico, int? tecnicoId, DateTime? fechaAtencion, string estado, int usuarioActualId);

    Task<IReadOnlyList<OrdenTrabajoDto>> ListarOrdenesAsync(int? equipoId = null);
    Task<OrdenTrabajoDto?> ObtenerOrdenAsync(int id);
    Task<ResultadoOperacion> CrearOrdenAsync(OrdenTrabajoCrearDto dto, int usuarioActualId);
    Task<ResultadoOperacion> AgregarAvanceAsync(int ordenId, string avance, int minutosAdicionales, int usuarioActualId);
    Task<ResultadoOperacion> AgregarRepuestoOrdenAsync(int ordenId, int articuloId, int cantidad, int usuarioActualId);
    Task<ResultadoOperacion> CambiarEstadoOrdenAsync(int ordenId, string nuevoEstado, int usuarioActualId);
    Task<ResultadoOperacion> CerrarOrdenAsync(int ordenId, int usuarioActualId);
}
