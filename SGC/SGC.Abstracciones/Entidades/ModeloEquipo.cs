namespace SGC.Abstracciones.Entidades;

public class ModeloEquipo
{
    public int Id { get; set; }
    public string Marca { get; set; } = "Canon";
    public string Modelo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
}
