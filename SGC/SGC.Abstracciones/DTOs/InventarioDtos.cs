using System.ComponentModel.DataAnnotations;

namespace SGC.Abstracciones.DTOs;

public class ArticuloDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal Costo { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public bool StockBajo => Activo && StockActual < StockMinimo;
    public bool Activo { get; set; }
    public List<int> ModelosCompatiblesIds { get; set; } = new();
    public List<string> ModelosCompatiblesNombres { get; set; } = new();
}

public class ArticuloCrearDto
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "El código debe tener entre 2 y 30 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(200, MinimumLength = 3)]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    public string Tipo { get; set; } = "Producto";

    [Range(0, 999999999, ErrorMessage = "El costo debe ser mayor o igual a 0.")]
    public decimal Costo { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El mínimo debe ser mayor o igual a 0.")]
    public int StockMinimo { get; set; }

    public List<int> ModelosCompatiblesIds { get; set; } = new();
}

public class ArticuloEditarDto : ArticuloCrearDto
{
    public int Id { get; set; }
    public bool Activo { get; set; } = true;
}

public class MovimientoInventarioCrearDto
{
    [Required(ErrorMessage = "Seleccione un artículo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un artículo válido.")]
    public int ArticuloId { get; set; }

    [Required(ErrorMessage = "Seleccione el tipo de movimiento.")]
    public string Tipo { get; set; } = "Entrada";

    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [StringLength(200, MinimumLength = 3)]
    public string Motivo { get; set; } = string.Empty;
}

public class MovimientoInventarioDto
{
    public int Id { get; set; }
    public string CodigoArticulo { get; set; } = string.Empty;
    public string DescripcionArticulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
}
