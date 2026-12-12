namespace SGC.Abstracciones.Entidades;

public class OrdenTrabajo
{
    public int Id { get; set; }
    public int SolicitudServicioId { get; set; }
    public SolicitudServicio SolicitudServicio { get; set; } = null!;

    public int ResponsableId { get; set; }
    public Usuario Responsable { get; set; } = null!;

    /// <summary>Pendiente, EnProceso, EsperandoRepuesto, Cerrada</summary>
    public string Estado { get; set; } = "Pendiente";
    public string? AvancesObservaciones { get; set; }
    public int TiempoInvertidoMinutos { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaCierre { get; set; }

    public ICollection<DetalleOrdenRepuesto> RepuestosUtilizados { get; set; } = new List<DetalleOrdenRepuesto>();
}

public class DetalleOrdenRepuesto
{
    public int Id { get; set; }
    public int OrdenTrabajoId { get; set; }
    public OrdenTrabajo OrdenTrabajo { get; set; } = null!;

    public int ArticuloId { get; set; }
    public Articulo Articulo { get; set; } = null!;

    public int Cantidad { get; set; }
    public bool DescontadoInventario { get; set; } = false;
}
