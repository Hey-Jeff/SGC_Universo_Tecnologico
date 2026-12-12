using System.ComponentModel.DataAnnotations;

namespace SGC.Abstracciones.DTOs;

public class ModeloEquipoGestionDto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public int CantidadEquipos { get; set; }
}

public class ModeloEquipoFormularioDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(80, ErrorMessage = "La marca no puede superar los 80 caracteres.")]
    public string Marca { get; set; } = "Canon";

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(120, ErrorMessage = "El modelo no puede superar los 120 caracteres.")]
    public string Modelo { get; set; } = string.Empty;
}
