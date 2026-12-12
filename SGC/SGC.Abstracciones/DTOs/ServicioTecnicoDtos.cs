using System.ComponentModel.DataAnnotations;

namespace SGC.Abstracciones.DTOs;

public class SolicitudServicioCrearDto
{
    [Required(ErrorMessage = "Seleccione un cliente.")]
    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "Seleccione un equipo.")]
    [Range(1, int.MaxValue)]
    public int EquipoId { get; set; }

    [Required(ErrorMessage = "Describa el problema o solicitud.")]
    [StringLength(500, MinimumLength = 5)]
    public string DescripcionProblema { get; set; } = string.Empty;

    public string? Diagnostico { get; set; }
    public int? TecnicoAsignadoId { get; set; }
    public DateTime? FechaAtencion { get; set; }
}

public class SolicitudServicioDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int EquipoId { get; set; }
    public string EquipoResumen { get; set; } = string.Empty;
    public string DescripcionProblema { get; set; } = string.Empty;
    public string? Diagnostico { get; set; }
    public string TecnicoNombre { get; set; } = "Sin asignar";
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaAtencion { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class OrdenTrabajoCrearDto
{
    [Range(1, int.MaxValue)]
    public int SolicitudServicioId { get; set; }
    [Range(1, int.MaxValue)]
    public int ResponsableId { get; set; }
    public string? AvancesObservaciones { get; set; }
}

public class OrdenRepuestoDto
{
    public int Id { get; set; }
    public string CodigoArticulo { get; set; } = string.Empty;
    public string DescripcionArticulo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public bool DescontadoInventario { get; set; }
}

public class OrdenTrabajoDto
{
    public int Id { get; set; }
    public int SolicitudServicioId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string EquipoResumen { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public string ResponsableNombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? AvancesObservaciones { get; set; }
    public int TiempoInvertidoMinutos { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaCierre { get; set; }
    public List<OrdenRepuestoDto> Repuestos { get; set; } = new();
}
