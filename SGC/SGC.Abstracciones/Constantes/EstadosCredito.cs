using SGC.Abstracciones.Entidades;

namespace SGC.Abstracciones.Constantes;

/// <summary>Estados de una gestión de crédito. Registrado y Devolución son los de Persona 3.</summary>
public static class EstadosCredito
{
    public const string Registrado = EstadosSolicitudCredito.Registrado;
    public const string Devolucion = EstadosSolicitudCredito.Devolucion;
    public const string Enviado = "Enviado";
    public const string Aprobado = "Aprobado";

    /// <summary>El analista trabaja las gestiones Registradas o en Devolución.</summary>
    public static bool PendienteAnalisis(string estado) => estado == Registrado || estado == Devolucion;

    public static string Etiqueta(string estado) => estado switch
    {
        Enviado => "Enviado a aprobación",
        _ => estado
    };
}
