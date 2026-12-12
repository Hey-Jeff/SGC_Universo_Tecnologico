using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;

namespace SGC.Abstracciones.Interfaces;

public interface IModeloEquipoRepositorio
{
    Task<IReadOnlyList<ModeloEquipoGestionDto>> ListarAsync(string? filtro, bool? activo);
    Task<ModeloEquipo?> ObtenerAsync(int id);
    Task<bool> ExisteAsync(string marca, string modelo, int? excluirId = null);
    Task<bool> AgregarAsync(ModeloEquipo modelo);
    Task<bool> GuardarAsync();
}
