using SGC.Abstracciones.Entidades;

namespace SGC.Abstracciones.Constantes;

/// Estados de una gestión de crédito. Registrado y Devolución
public static class EstadosCredito
{
    public const string Registrado = EstadosSolicitudCredito.Registrado;
    public const string Devolucion = EstadosSolicitudCredito.Devolucion;
    public const string Enviado = "Enviado";
    public const string Aprobado = "Aprobado";

    /// El analista trabaja las gestiones Registradas o en Devolución
    public static bool PendienteAnalisis(string estado) => estado == Registrado || estado == Devolucion;

    public static string Etiqueta(string estado) => estado switch
    {
        Enviado => "Enviado a aprobación",
        _ => estado
    };
}
