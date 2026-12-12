using SGC.Abstracciones.DTOs;

namespace SGC.Abstracciones.Interfaces;

public interface ITransaccionSgc
{
    Task<ResultadoOperacion> EjecutarAsync(Func<Task<ResultadoOperacion>> operacion);
}
