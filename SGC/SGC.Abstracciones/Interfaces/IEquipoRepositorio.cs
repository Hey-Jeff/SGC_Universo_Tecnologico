using SGC.Abstracciones.Entidades;

namespace SGC.Abstracciones.Interfaces;

public interface IEquipoRepositorio
{
    Task<IReadOnlyList<Equipo>> ObtenerTodosAsync(string? filtro = null, int? clienteId = null);
    Task<Equipo?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteSerieAsync(string serie, int? excluirId = null);
    Task<IReadOnlyList<ModeloEquipo>> ObtenerModelosActivosAsync();
    Task AgregarAsync(Equipo equipo);
    Task ActualizarAsync(Equipo equipo);
}

public interface ILecturaMensualRepositorio
{
    Task<IReadOnlyList<LecturaMensual>> ObtenerPorEquipoAsync(int equipoId, string? periodo = null);
    Task<LecturaMensual?> ObtenerUltimaLecturaAsync(int equipoId);
    Task<bool> ExistePeriodoAsync(int equipoId, string periodo);
    Task AgregarAsync(LecturaMensual lectura);
}
