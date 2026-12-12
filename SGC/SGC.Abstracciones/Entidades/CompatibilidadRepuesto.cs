namespace SGC.Abstracciones.Entidades;

public class CompatibilidadRepuesto
{
    public int ArticuloId { get; set; }
    public Articulo Articulo { get; set; } = null!;

    public int ModeloEquipoId { get; set; }
    public ModeloEquipo ModeloEquipo { get; set; } = null!;
}
