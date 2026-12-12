namespace SGC.Abstracciones.Entidades;

public class Articulo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    /// <summary>Producto, Consumible o Repuesto</summary>
    public string Tipo { get; set; } = "Producto";
    public decimal Costo { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<CompatibilidadRepuesto> Compatibilidades { get; set; } = new List<CompatibilidadRepuesto>();
    public ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
}
