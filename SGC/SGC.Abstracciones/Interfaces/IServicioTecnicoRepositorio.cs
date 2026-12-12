using SGC.Abstracciones.Entidades;

namespace SGC.Abstracciones.Interfaces;

public interface IServicioTecnicoRepositorio
{
    Task<IReadOnlyList<SolicitudServicio>> ObtenerSolicitudesAsync(string? estado = null);
    Task<SolicitudServicio?> ObtenerSolicitudPorIdAsync(int id);
    Task AgregarSolicitudAsync(SolicitudServicio solicitud);
    Task ActualizarSolicitudAsync(SolicitudServicio solicitud);

    Task<IReadOnlyList<OrdenTrabajo>> ObtenerOrdenesAsync(int? equipoId = null);
    Task<OrdenTrabajo?> ObtenerOrdenPorIdAsync(int id);
    Task AgregarOrdenAsync(OrdenTrabajo orden);
    Task ActualizarOrdenAsync(OrdenTrabajo orden);
}
