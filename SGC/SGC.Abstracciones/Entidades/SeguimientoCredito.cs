namespace SGC.Abstracciones.Entidades;

/// <summary>Cada cambio de una gestión de crédito (tracking). Nunca se modifica ni se borra.</summary>
public class MovimientoCredito
{
    public int Id { get; set; }
    public int SolicitudCreditoId { get; set; }
    public SolicitudCredito Solicitud { get; set; } = null!;
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public string Accion { get; set; } = string.Empty;
    public string? EstadoAnterior { get; set; }
    public string EstadoNuevo { get; set; } = string.Empty;
    public string Comentario { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

/// <summary>Documento (PDF/PNG/JPG) que el analista adjunta a una gestión.</summary>
public class DocumentoCredito
{
    public int Id { get; set; }
    public int SolicitudCreditoId { get; set; }
    public SolicitudCredito Solicitud { get; set; } = null!;
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public byte[] Contenido { get; set; } = Array.Empty<byte>();
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}
