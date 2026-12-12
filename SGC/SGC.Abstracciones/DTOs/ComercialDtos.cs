using System.ComponentModel.DataAnnotations;

namespace SGC.Abstracciones.DTOs;

public class CotizacionLineaCrearDto
{
    [Range(1, int.MaxValue)]
    public int ArticuloId { get; set; }
    [Range(1, 9999)]
    public int Cantidad { get; set; }
    [Range(0, 999999999)]
    public decimal PrecioUnitario { get; set; }
}

public class CotizacionCrearDto
{
    public int? ClienteId { get; set; }
    [StringLength(150)]
    public string? NombreProspecto { get; set; }
    [Range(0, 100)]
    public decimal PorcentajeImpuesto { get; set; } = 13m;
    public string EstadoInicial { get; set; } = "Borrador";

    public List<CotizacionLineaCrearDto> Lineas { get; set; } = new();
}

public class CotizacionDto
{
    public int Id { get; set; }
    public string Destinatario { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
}

public class OperacionComercialCrearDto
{
    [Required(ErrorMessage = "Seleccione un cliente.")]
    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }

    public int? EquipoId { get; set; }

    [Required]
    public string TipoOperacion { get; set; } = "VentaDirecta"; // VentaDirecta | ContratoAlquiler

    [Required]
    public DateTime FechaOperacion { get; set; } = DateTime.Today;

    [Range(0, 999999999)]
    public decimal MontoTotal { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }
}

public class OperacionComercialDto
{
    public int Id { get; set; }
    public string TipoOperacion { get; set; } = string.Empty;
    public string ClienteNombre { get; set; } = string.Empty;
    public string? EquipoResumen { get; set; }
    public DateTime FechaOperacion { get; set; }
    public decimal MontoTotal { get; set; }
    public DateTime? FechaFinCoberturaMantenimiento { get; set; }
    public string? Observaciones { get; set; }
}
