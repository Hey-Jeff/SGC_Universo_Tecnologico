using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.LogicaDeNegocio.Servicios;

public sealed class ModeloEquipoService : IModeloEquipoService
{
    private readonly IModeloEquipoRepositorio _repo;
    private readonly IBitacoraService _bitacora;
    private readonly ITransaccionSgc _transaccion;

    public ModeloEquipoService(IModeloEquipoRepositorio repo, IBitacoraService bitacora, ITransaccionSgc transaccion)
    {
        _repo = repo;
        _bitacora = bitacora;
        _transaccion = transaccion;
    }

    public Task<IReadOnlyList<ModeloEquipoGestionDto>> ListarAsync(string? filtro, bool? activo) => _repo.ListarAsync(filtro, activo);

    public async Task<ModeloEquipoFormularioDto?> ObtenerAsync(int id)
    {
        var x = await _repo.ObtenerAsync(id);
        return x is null ? null : new ModeloEquipoFormularioDto { Id = x.Id, Marca = x.Marca, Modelo = x.Modelo };
    }

    public Task<ResultadoOperacion> CrearAsync(ModeloEquipoFormularioDto dto, int usuarioId) => _transaccion.EjecutarAsync(async () =>
    {
        var marca = (dto.Marca ?? string.Empty).Trim();
        var modelo = (dto.Modelo ?? string.Empty).Trim();
        if (!Valido(marca, modelo)) return ResultadoOperacion.Fallo("Ingrese una marca y un modelo válidos.");
        if (await _repo.ExisteAsync(marca, modelo)) return ResultadoOperacion.Fallo("Ya existe un modelo con esa marca y nombre.");
        var x = new ModeloEquipo { Marca = marca, Modelo = modelo, Activo = true };
        if (!await _repo.AgregarAsync(x)) return ResultadoOperacion.Fallo("Ya existe un modelo con esa marca y nombre.");
        await _bitacora.RegistrarAsync(usuarioId, "ModeloEquipo", x.Id.ToString(), "Crear", $"Modelo creado: {marca} {modelo}.");
        return ResultadoOperacion.Ok("Modelo registrado correctamente.");
    });

    public Task<ResultadoOperacion> EditarAsync(ModeloEquipoFormularioDto dto, int usuarioId) => _transaccion.EjecutarAsync(async () =>
    {
        var x = await _repo.ObtenerAsync(dto.Id);
        if (x is null) return ResultadoOperacion.Fallo("El modelo no existe.");
        var marca = (dto.Marca ?? string.Empty).Trim();
        var modelo = (dto.Modelo ?? string.Empty).Trim();
        if (!Valido(marca, modelo)) return ResultadoOperacion.Fallo("Ingrese una marca y un modelo válidos.");
        if (await _repo.ExisteAsync(marca, modelo, x.Id)) return ResultadoOperacion.Fallo("Ya existe otro modelo con esa marca y nombre.");
        var anterior = $"{x.Marca} {x.Modelo}";
        x.Marca = marca;
        x.Modelo = modelo;
        if (!await _repo.GuardarAsync()) return ResultadoOperacion.Fallo("Ya existe otro modelo con esa marca y nombre.");
        await _bitacora.RegistrarAsync(usuarioId, "ModeloEquipo", x.Id.ToString(), "Editar", $"{anterior} → {marca} {modelo}.");
        return ResultadoOperacion.Ok("Modelo actualizado correctamente.");
    });

    public Task<ResultadoOperacion> CambiarEstadoAsync(int id, bool activo, int usuarioId) => _transaccion.EjecutarAsync(async () =>
    {
        var x = await _repo.ObtenerAsync(id);
        if (x is null) return ResultadoOperacion.Fallo("El modelo no existe.");
        if (x.Activo == activo) return ResultadoOperacion.Ok("El modelo ya tiene el estado solicitado.");
        x.Activo = activo;
        if (!await _repo.GuardarAsync()) return ResultadoOperacion.Fallo("No se pudo actualizar el estado.");
        await _bitacora.RegistrarAsync(usuarioId, "ModeloEquipo", x.Id.ToString(), activo ? "Activar" : "Inactivar", $"{x.Marca} {x.Modelo}.");
        return ResultadoOperacion.Ok(activo ? "Modelo activado." : "Modelo inactivado. Se conservan los equipos y repuestos asociados.");
    });

    private static bool Valido(string marca, string modelo) => marca.Length is > 0 and <= 80 && modelo.Length is > 0 and <= 120;
}
