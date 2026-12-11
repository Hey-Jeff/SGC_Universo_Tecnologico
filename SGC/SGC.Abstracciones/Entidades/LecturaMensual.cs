namespace SGC.Abstracciones.Entidades;

public class LecturaMensual
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public Equipo Equipo { get; set; } = null!;

    /// <summary>Formato YYYY-MM (ej. 2026-10)</summary>
    public string Periodo { get; set; } = string.Empty;
    public int ValorContador { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public int UsuarioRegistroId { get; set; }
    public Usuario UsuarioRegistro { get; set; } = null!;
}
