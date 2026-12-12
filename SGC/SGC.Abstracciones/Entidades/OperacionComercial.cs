namespace SGC.Abstracciones.Entidades;

public class OperacionComercial
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int? EquipoId { get; set; }
    public Equipo? Equipo { get; set; }

    /// <summary>VentaDirecta o ContratoAlquiler</summary>
    public string TipoOperacion { get; set; } = "VentaDirecta";
    public DateTime FechaOperacion { get; set; } = DateTime.UtcNow;
    public decimal MontoTotal { get; set; }

    /// <summary>CA-06.2: 4 meses de cobertura de mantenimiento en ventas directas de equipo</summary>
    public DateTime? FechaFinCoberturaMantenimiento { get; set; }
    public string? Observaciones { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}
