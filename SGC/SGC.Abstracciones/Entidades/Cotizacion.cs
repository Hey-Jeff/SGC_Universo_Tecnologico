namespace SGC.Abstracciones.Entidades;

public class Cotizacion
{
    public int Id { get; set; }
    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public string? NombreProspecto { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    /// <summary>Borrador, Pendiente, Aprobada, Rechazada</summary>
    public string Estado { get; set; } = "Borrador";
    public decimal PorcentajeImpuesto { get; set; } = 13m;

    public decimal Subtotal { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public ICollection<DetalleCotizacion> Detalles { get; set; } = new List<DetalleCotizacion>();
}

public class DetalleCotizacion
{
    public int Id { get; set; }
    public int CotizacionId { get; set; }
    public Cotizacion Cotizacion { get; set; } = null!;

    public int ArticuloId { get; set; }
    public Articulo Articulo { get; set; } = null!;

    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal SubtotalLinea { get; set; }
}
