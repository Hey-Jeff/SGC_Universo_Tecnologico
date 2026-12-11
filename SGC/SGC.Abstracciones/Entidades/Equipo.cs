namespace SGC.Abstracciones.Entidades;

public class Equipo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int ModeloEquipoId { get; set; }
    public ModeloEquipo ModeloEquipo { get; set; } = null!;

    public string? Serie { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public string Estado { get; set; } = "Operativo"; // Operativo, Mantenimiento, Inactivo
    public bool EnAlquiler { get; set; } = false;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public ICollection<LecturaMensual> Lecturas { get; set; } = new List<LecturaMensual>();
}
