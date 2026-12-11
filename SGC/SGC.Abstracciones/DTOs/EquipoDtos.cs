using System.ComponentModel.DataAnnotations;

namespace SGC.Abstracciones.DTOs;

public class ModeloEquipoDto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string NombreCompleto => $"{Marca} {Modelo}";
}

public class EquipoDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string ClienteIdentificacion { get; set; } = string.Empty;
    public int ModeloEquipoId { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string? Serie { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public bool EnAlquiler { get; set; }
    public DateTime FechaRegistro { get; set; }
}

public class EquipoCrearDto
{
    [Required(ErrorMessage = "Debe seleccionar un cliente.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente válido.")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un modelo de equipo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un modelo válido.")]
    public int ModeloEquipoId { get; set; }

    [StringLength(60, ErrorMessage = "La serie no puede superar los 60 caracteres.")]
    public string? Serie { get; set; }

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "La ubicación debe tener entre 2 y 120 caracteres.")]
    public string Ubicacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(30)]
    public string Estado { get; set; } = "Operativo";

    public bool EnAlquiler { get; set; }
}

public class EquipoEditarDto : EquipoCrearDto
{
    public int Id { get; set; }
}

public class LecturaMensualDto
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public string EquipoResumen { get; set; } = string.Empty;
    public string ClienteNombre { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
    public int ValorContador { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
}

public class LecturaMensualCrearDto
{
    [Required(ErrorMessage = "El equipo es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un equipo válido.")]
    public int EquipoId { get; set; }

    [Required(ErrorMessage = "El período mensual es obligatorio (ej. 2026-10).")]
    [RegularExpression(@"^\d{4}-(0[1-9]|1[0-2])$", ErrorMessage = "El período debe tener formato YYYY-MM.")]
    public string Periodo { get; set; } = DateTime.UtcNow.ToString("yyyy-MM");

    [Required(ErrorMessage = "El valor del contador es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "El contador no puede ser negativo.")]
    public int ValorContador { get; set; }
}

public class EquipoFichaDto
{
    public EquipoDto Equipo { get; set; } = new();
    public IReadOnlyList<LecturaMensualDto> Lecturas { get; set; } = Array.Empty<LecturaMensualDto>();
}
