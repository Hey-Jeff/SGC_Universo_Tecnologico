namespace SGC.Abstracciones.Entidades;

public class SolicitudServicio
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int EquipoId { get; set; }
    public Equipo Equipo { get; set; } = null!;

    public string DescripcionProblema { get; set; } = string.Empty;
    public string? Diagnostico { get; set; }
    public int? TecnicoAsignadoId { get; set; }
    public Usuario? TecnicoAsignado { get; set; }

    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
    public DateTime? FechaAtencion { get; set; }
    /// <summary>Abierta, EnDiagnostico, ConOrden, Cerrada</summary>
    public string Estado { get; set; } = "Abierta";

    public ICollection<OrdenTrabajo> Ordenes { get; set; } = new List<OrdenTrabajo>();
}
