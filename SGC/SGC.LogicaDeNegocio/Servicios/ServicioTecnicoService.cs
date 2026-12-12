using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.LogicaDeNegocio.Servicios;

public class ServicioTecnicoService : IServicioTecnicoService
{
    private readonly IServicioTecnicoRepositorio _repo;
    private readonly IEquipoRepositorio _equipos;
    private readonly IInventarioService _inventario;
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IArticuloRepositorio _articulos;
    private readonly IBitacoraService _bitacora;
    private readonly ITransaccionSgc _transaccion;

    public ServicioTecnicoService(
        IServicioTecnicoRepositorio repo,
        IEquipoRepositorio equipos,
        IInventarioService inventario,
        IUsuarioRepositorio usuarios,
        IArticuloRepositorio articulos,
        IBitacoraService bitacora,
        ITransaccionSgc transaccion)
    {
        _repo = repo;
        _equipos = equipos;
        _inventario = inventario;
        _usuarios = usuarios;
        _articulos = articulos;
        _bitacora = bitacora;
        _transaccion = transaccion;
    }

    public async Task<IReadOnlyList<SolicitudServicioDto>> ListarSolicitudesAsync(string? estado = null)
    {
        var lista = await _repo.ObtenerSolicitudesAsync(estado);
        return lista.Select(s => new SolicitudServicioDto
        {
            Id = s.Id,
            ClienteId = s.ClienteId,
            ClienteNombre = s.Cliente.NombreCompleto,
            EquipoId = s.EquipoId,
            EquipoResumen = $"EQ-{s.Equipo.Id} · {s.Equipo.ModeloEquipo.Modelo} ({s.Equipo.Serie ?? "S/N"})",
            DescripcionProblema = s.DescripcionProblema,
            Diagnostico = s.Diagnostico,
            TecnicoNombre = s.TecnicoAsignado?.Nombre ?? "Sin asignar",
            FechaSolicitud = s.FechaSolicitud,
            FechaAtencion = s.FechaAtencion,
            Estado = s.Estado
        }).ToList();
    }

    public async Task<ResultadoOperacion> CrearSolicitudAsync(SolicitudServicioCrearDto dto, int usuarioActualId)
    {
        var equipo = await _equipos.ObtenerPorIdAsync(dto.EquipoId);
        if (equipo is null) return ResultadoOperacion.Fallo("El equipo seleccionado no existe.");
        if (equipo.ClienteId != dto.ClienteId)
            return ResultadoOperacion.Fallo("El equipo seleccionado no pertenece al cliente indicado.");

        if (dto.TecnicoAsignadoId.HasValue && (await _usuarios.ObtenerPorIdAsync(dto.TecnicoAsignadoId.Value))?.Activo != true)
            return ResultadoOperacion.Fallo("Seleccione un técnico activo válido.");
        var sol = new SolicitudServicio
        {
            ClienteId = dto.ClienteId,
            EquipoId = dto.EquipoId,
            DescripcionProblema = dto.DescripcionProblema.Trim(),
            Diagnostico = dto.Diagnostico?.Trim(),
            TecnicoAsignadoId = dto.TecnicoAsignadoId,
            FechaSolicitud = DateTime.UtcNow,
            FechaAtencion = dto.FechaAtencion,
            Estado = "Abierta"
        };

        await _repo.AgregarSolicitudAsync(sol);
        await _bitacora.RegistrarAsync(usuarioActualId, "SolicitudServicio", $"SOL-{sol.Id}", "Crear",
            $"Solicitud SOL-{sol.Id} creada para EQ-{equipo.Id}.");

        return ResultadoOperacion.Ok($"Solicitud técnica SOL-{sol.Id} registrada.");
    }

    public async Task<ResultadoOperacion> ActualizarDiagnosticoAsync(
        int id, string diagnostico, int? tecnicoId, DateTime? fechaAtencion, string estado, int usuarioActualId)
    {
        var sol = await _repo.ObtenerSolicitudPorIdAsync(id);
        if (sol is null) return ResultadoOperacion.Fallo("La solicitud no existe.");

        if (tecnicoId.HasValue && (await _usuarios.ObtenerPorIdAsync(tecnicoId.Value))?.Activo != true)
            return ResultadoOperacion.Fallo("Seleccione un técnico activo válido.");
        if (!string.IsNullOrWhiteSpace(estado) && estado.Trim() is not ("Abierta" or "EnDiagnostico" or "ConOrden" or "Cerrada"))
            return ResultadoOperacion.Fallo("Estado de solicitud inválido.");
        sol.Diagnostico = diagnostico?.Trim();
        sol.TecnicoAsignadoId = tecnicoId;
        sol.FechaAtencion = fechaAtencion ?? DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(estado)) sol.Estado = estado.Trim();

        await _repo.ActualizarSolicitudAsync(sol);
        await _bitacora.RegistrarAsync(usuarioActualId, "SolicitudServicio", $"SOL-{sol.Id}", "Diagnostico",
            $"Actualización técnica en SOL-{sol.Id}. Estado: {sol.Estado}.");

        return ResultadoOperacion.Ok("Diagnóstico y asignación guardados.");
    }

    public async Task<IReadOnlyList<OrdenTrabajoDto>> ListarOrdenesAsync(int? equipoId = null)
    {
        var lista = await _repo.ObtenerOrdenesAsync(equipoId);
        return lista.Select(ADto).ToList();
    }

    public async Task<OrdenTrabajoDto?> ObtenerOrdenAsync(int id)
    {
        var orden = await _repo.ObtenerOrdenPorIdAsync(id);
        return orden is null ? null : ADto(orden);
    }

    public Task<ResultadoOperacion> CrearOrdenAsync(OrdenTrabajoCrearDto dto, int usuarioActualId) =>
        _transaccion.EjecutarAsync(() => CrearOrdenAsyncInternoAsync(dto, usuarioActualId));

    private async Task<ResultadoOperacion> CrearOrdenAsyncInternoAsync(OrdenTrabajoCrearDto dto, int usuarioActualId)
    {
        var sol = await _repo.ObtenerSolicitudPorIdAsync(dto.SolicitudServicioId);
        if (sol is null) return ResultadoOperacion.Fallo("La solicitud técnica no existe.");

        if (sol.Estado == "Cerrada") return ResultadoOperacion.Fallo("La solicitud está cerrada.");
        if ((await _usuarios.ObtenerPorIdAsync(dto.ResponsableId))?.Activo != true)
            return ResultadoOperacion.Fallo("Seleccione un responsable activo válido.");
        var orden = new OrdenTrabajo
        {
            SolicitudServicioId = sol.Id,
            ResponsableId = dto.ResponsableId,
            Estado = "Pendiente",
            AvancesObservaciones = dto.AvancesObservaciones?.Trim(),
            TiempoInvertidoMinutos = 0,
            FechaCreacion = DateTime.UtcNow
        };

        sol.Estado = "ConOrden";
        await _repo.AgregarOrdenAsync(orden);
        await _repo.ActualizarSolicitudAsync(sol);

        await _bitacora.RegistrarAsync(usuarioActualId, "OrdenTrabajo", $"OT-{orden.Id}", "Crear",
            $"Orden OT-{orden.Id} creada desde SOL-{sol.Id}.");

        return ResultadoOperacion.Ok($"Orden de trabajo OT-{orden.Id} creada.");
    }

    public async Task<ResultadoOperacion> AgregarAvanceAsync(int ordenId, string avance, int minutosAdicionales, int usuarioActualId)
    {
        var orden = await _repo.ObtenerOrdenPorIdAsync(ordenId);
        if (orden is null) return ResultadoOperacion.Fallo("La orden no existe.");
        if (orden.Estado == "Cerrada") return ResultadoOperacion.Fallo("No se puede modificar una orden cerrada.");
        if (minutosAdicionales < 0) return ResultadoOperacion.Fallo("El tiempo invertido no puede ser negativo.");

        var sello = $"[{DateTime.UtcNow:dd/MM HH:mm}] {avance.Trim()} ({minutosAdicionales} min)";
        orden.AvancesObservaciones = string.IsNullOrWhiteSpace(orden.AvancesObservaciones)
            ? sello
            : $"{orden.AvancesObservaciones}\n{sello}";
        orden.TiempoInvertidoMinutos += minutosAdicionales;

        await _repo.ActualizarOrdenAsync(orden);
        await _bitacora.RegistrarAsync(usuarioActualId, "OrdenTrabajo", $"OT-{orden.Id}", "Avance", sello);

        return ResultadoOperacion.Ok("Avance y tiempo registrados en la orden.");
    }

    public async Task<ResultadoOperacion> AgregarRepuestoOrdenAsync(int ordenId, int articuloId, int cantidad, int usuarioActualId)
    {
        var orden = await _repo.ObtenerOrdenPorIdAsync(ordenId);
        if (orden is null) return ResultadoOperacion.Fallo("La orden no existe.");
        if (orden.Estado == "Cerrada") return ResultadoOperacion.Fallo("No se pueden agregar repuestos a una orden cerrada.");
        if (cantidad <= 0) return ResultadoOperacion.Fallo("La cantidad debe ser mayor a cero.");

        var articulo = await _articulos.ObtenerPorIdAsync(articuloId);
        if (articulo is null || !articulo.Activo)
            return ResultadoOperacion.Fallo("Seleccione un artículo activo válido.");
        orden.RepuestosUtilizados.Add(new DetalleOrdenRepuesto
        {
            OrdenTrabajoId = orden.Id,
            ArticuloId = articuloId,
            Cantidad = cantidad,
            DescontadoInventario = false
        });

        await _repo.ActualizarOrdenAsync(orden);
        await _bitacora.RegistrarAsync(usuarioActualId, "OrdenTrabajo", $"OT-{orden.Id}", "AgregarRepuesto",
            $"Se asocian {cantidad} unidades del artículo ID {articuloId} a OT-{orden.Id}.");

        return ResultadoOperacion.Ok("Repuesto asociado a la orden (se descontará del inventario al cerrar).");
    }

    public async Task<ResultadoOperacion> CambiarEstadoOrdenAsync(int ordenId, string nuevoEstado, int usuarioActualId)
    {
        var orden = await _repo.ObtenerOrdenPorIdAsync(ordenId);
        if (orden is null) return ResultadoOperacion.Fallo("La orden no existe.");
        if (orden.Estado == "Cerrada") return ResultadoOperacion.Fallo("La orden ya está cerrada y no permite cambios de estado.");
        if (nuevoEstado is not ("Pendiente" or "EnProceso" or "EsperandoRepuesto" or "Cerrada"))
            return ResultadoOperacion.Fallo("Estado de orden inválido.");
        if (nuevoEstado == "Cerrada") return await CerrarOrdenAsync(ordenId, usuarioActualId);

        var anterior = orden.Estado;
        orden.Estado = nuevoEstado.Trim();
        await _repo.ActualizarOrdenAsync(orden);

        await _bitacora.RegistrarAsync(usuarioActualId, "OrdenTrabajo", $"OT-{orden.Id}", "CambioEstado",
            $"OT-{orden.Id}: {anterior} -> {orden.Estado}.");

        return ResultadoOperacion.Ok($"Estado de OT-{orden.Id} actualizado a {orden.Estado}.");
    }

    public Task<ResultadoOperacion> CerrarOrdenAsync(int ordenId, int usuarioActualId) =>
        _transaccion.EjecutarAsync(() => CerrarOrdenAsyncInternoAsync(ordenId, usuarioActualId));

    private async Task<ResultadoOperacion> CerrarOrdenAsyncInternoAsync(int ordenId, int usuarioActualId)
    {
        var orden = await _repo.ObtenerOrdenPorIdAsync(ordenId);
        if (orden is null) return ResultadoOperacion.Fallo("La orden no existe.");
        if (orden.Estado == "Cerrada") return ResultadoOperacion.Fallo("La orden ya fue cerrada previamente.");

        // CA-04.3: Descontar una sola vez del inventario los repuestos consumidos al cerrar la orden
        foreach (var item in orden.RepuestosUtilizados.Where(r => !r.DescontadoInventario))
        {
            var resSalida = await _inventario.RegistrarMovimientoAsync(new MovimientoInventarioCrearDto
            {
                ArticuloId = item.ArticuloId,
                Tipo = "Salida",
                Cantidad = item.Cantidad,
                Motivo = $"Consumo en cierre de Orden de Trabajo OT-{orden.Id}"
            }, usuarioActualId);

            if (!resSalida.Exito)
            {
                return ResultadoOperacion.Fallo($"No se pudo cerrar la orden: {resSalida.Mensaje}");
            }

            item.DescontadoInventario = true;
        }

        orden.Estado = "Cerrada";
        orden.FechaCierre = DateTime.UtcNow;
        orden.SolicitudServicio.Estado = "Cerrada";

        await _repo.ActualizarOrdenAsync(orden);
        await _bitacora.RegistrarAsync(usuarioActualId, "OrdenTrabajo", $"OT-{orden.Id}", "Cerrar",
            $"Orden OT-{orden.Id} cerrada. Repuestos descontados del inventario.");

        return ResultadoOperacion.Ok($"Orden OT-{orden.Id} cerrada correctamente.");
    }

    private static OrdenTrabajoDto ADto(OrdenTrabajo o) => new()
    {
        Id = o.Id,
        SolicitudServicioId = o.SolicitudServicioId,
        ClienteNombre = o.SolicitudServicio.Cliente.NombreCompleto,
        EquipoResumen = $"EQ-{o.SolicitudServicio.Equipo.Id} · {o.SolicitudServicio.Equipo.ModeloEquipo.Modelo}",
        Diagnostico = o.SolicitudServicio.Diagnostico ?? o.SolicitudServicio.DescripcionProblema,
        ResponsableNombre = o.Responsable.Nombre,
        Estado = o.Estado,
        AvancesObservaciones = o.AvancesObservaciones,
        TiempoInvertidoMinutos = o.TiempoInvertidoMinutos,
        FechaCreacion = o.FechaCreacion,
        FechaCierre = o.FechaCierre,
        Repuestos = o.RepuestosUtilizados.Select(r => new OrdenRepuestoDto
        {
            Id = r.Id,
            CodigoArticulo = r.Articulo.Codigo,
            DescripcionArticulo = r.Articulo.Descripcion,
            Cantidad = r.Cantidad,
            DescontadoInventario = r.DescontadoInventario
        }).ToList()
    };
}
