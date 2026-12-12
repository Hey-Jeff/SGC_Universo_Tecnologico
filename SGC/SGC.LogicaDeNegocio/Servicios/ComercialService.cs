using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.LogicaDeNegocio.Servicios;

public class ComercialService : IComercialService
{
    private static readonly HashSet<string> EstadosCotizacion = new(StringComparer.OrdinalIgnoreCase)
        { "Borrador", "Pendiente", "Aprobada", "Rechazada" };

    private readonly IComercialRepositorio _comercial;
    private readonly IArticuloRepositorio _articulos;
    private readonly IClienteRepositorio _clientes;
    private readonly IEquipoRepositorio _equipos;
    private readonly IBitacoraService _bitacora;
    private readonly ITransaccionSgc _transaccion;

    public ComercialService(
        IComercialRepositorio comercial,
        IArticuloRepositorio articulos,
        IClienteRepositorio clientes,
        IEquipoRepositorio equipos,
        IBitacoraService bitacora,
        ITransaccionSgc transaccion)
    {
        _comercial = comercial;
        _articulos = articulos;
        _clientes = clientes;
        _equipos = equipos;
        _bitacora = bitacora;
        _transaccion = transaccion;
    }

    public async Task<IReadOnlyList<CotizacionDto>> ListarCotizacionesAsync(string? estado = null)
    {
        var lista = await _comercial.ObtenerCotizacionesAsync(estado);
        return lista.Select(c => new CotizacionDto
        {
            Id = c.Id,
            Destinatario = c.Cliente is not null ? c.Cliente.NombreCompleto : (c.NombreProspecto ?? "Prospecto"),
            Fecha = c.Fecha,
            Estado = c.Estado,
            Subtotal = c.Subtotal,
            Impuesto = c.Impuesto,
            Total = c.Total
        }).ToList();
    }

    public async Task<ResultadoOperacion> CrearCotizacionAsync(CotizacionCrearDto dto, int usuarioActualId)
    {
        if (dto.ClienteId is null && string.IsNullOrWhiteSpace(dto.NombreProspecto))
            return ResultadoOperacion.Fallo("Debe asociar la cotización a un cliente registrado o indicar un prospecto.");

        if (dto.ClienteId.HasValue)
        {
            var cliente = await _clientes.ObtenerPorIdAsync(dto.ClienteId.Value);
            if (cliente is null || !cliente.Activo)
                return ResultadoOperacion.Fallo("Seleccione un cliente activo válido.");
        }
        if (dto.PorcentajeImpuesto < 0 || dto.PorcentajeImpuesto > 100)
            return ResultadoOperacion.Fallo("El impuesto debe estar entre 0 y 100.");
        if (dto.Lineas.Any(l => l.ArticuloId <= 0 || l.Cantidad <= 0 || l.Cantidad > 9999 || l.PrecioUnitario < 0 || l.PrecioUnitario > 999999999m))
            return ResultadoOperacion.Fallo("Revise los artículos, cantidades y precios de las líneas.");
        var lineasValidas = dto.Lineas.ToList();
        var articulos = await _articulos.ObtenerTodosAsync(soloActivos: true);
        if (lineasValidas.Select(l => l.ArticuloId).Except(articulos.Select(a => a.Id)).Any())
            return ResultadoOperacion.Fallo("Algún artículo no existe o está inactivo.");
        if (lineasValidas.Count == 0)
            return ResultadoOperacion.Fallo("Debe agregar al menos una línea de detalle a la cotización.");

        var estado = EstadosCotizacion.Contains(dto.EstadoInicial) ? dto.EstadoInicial : "Borrador";

        decimal subtotal = 0m;
        var detalles = new List<DetalleCotizacion>();
        foreach (var l in lineasValidas)
        {
            var subLinea = Math.Round(l.Cantidad * l.PrecioUnitario, 2);
            subtotal += subLinea;
            detalles.Add(new DetalleCotizacion
            {
                ArticuloId = l.ArticuloId,
                Cantidad = l.Cantidad,
                PrecioUnitario = l.PrecioUnitario,
                SubtotalLinea = subLinea
            });
        }

        var impuesto = Math.Round(subtotal * (dto.PorcentajeImpuesto / 100m), 2);
        var total = subtotal + impuesto;

        var cotizacion = new Cotizacion
        {
            ClienteId = dto.ClienteId,
            NombreProspecto = dto.ClienteId is null ? dto.NombreProspecto?.Trim() : null,
            Fecha = DateTime.UtcNow,
            Estado = estado,
            PorcentajeImpuesto = dto.PorcentajeImpuesto,
            Subtotal = subtotal,
            Impuesto = impuesto,
            Total = total,
            UsuarioId = usuarioActualId,
            Detalles = detalles
        };

        await _comercial.AgregarCotizacionAsync(cotizacion);
        await _bitacora.RegistrarAsync(usuarioActualId, "Cotizacion", $"CTZ-{cotizacion.Id}", "Crear",
            $"Cotización CTZ-{cotizacion.Id} creada en estado {estado}. Total: ₡{total:N2}.");

        return ResultadoOperacion.Ok($"Cotización CTZ-{cotizacion.Id} registrada correctamente.");
    }

    public async Task<ResultadoOperacion> CambiarEstadoCotizacionAsync(int id, string nuevoEstado, int usuarioActualId)
    {
        var ctz = await _comercial.ObtenerCotizacionPorIdAsync(id);
        if (ctz is null) return ResultadoOperacion.Fallo("La cotización no existe.");
        if (!EstadosCotizacion.Contains(nuevoEstado)) return ResultadoOperacion.Fallo("Estado de cotización inválido.");

        var anterior = ctz.Estado;
        ctz.Estado = nuevoEstado;
        await _comercial.ActualizarCotizacionAsync(ctz);

        await _bitacora.RegistrarAsync(usuarioActualId, "Cotizacion", $"CTZ-{ctz.Id}", "CambioEstado",
            $"Cotización CTZ-{ctz.Id}: {anterior} -> {nuevoEstado}.");

        return ResultadoOperacion.Ok($"Estado actualizado a {nuevoEstado}.");
    }

    public async Task<IReadOnlyList<OperacionComercialDto>> ListarOperacionesAsync(string? tipo = null)
    {
        var lista = await _comercial.ObtenerOperacionesAsync(tipo);
        return lista.Select(o => new OperacionComercialDto
        {
            Id = o.Id,
            TipoOperacion = o.TipoOperacion,
            ClienteNombre = o.Cliente.NombreCompleto,
            EquipoResumen = o.Equipo is null ? null : $"EQ-{o.Equipo.Id} ({o.Equipo.ModeloEquipo.Modelo})",
            FechaOperacion = o.FechaOperacion,
            MontoTotal = o.MontoTotal,
            FechaFinCoberturaMantenimiento = o.FechaFinCoberturaMantenimiento,
            Observaciones = o.Observaciones
        }).ToList();
    }

    public Task<ResultadoOperacion> RegistrarOperacionAsync(OperacionComercialCrearDto dto, int usuarioActualId) =>
        _transaccion.EjecutarAsync(() => RegistrarOperacionAsyncInternoAsync(dto, usuarioActualId));

    private async Task<ResultadoOperacion> RegistrarOperacionAsyncInternoAsync(OperacionComercialCrearDto dto, int usuarioActualId)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(dto.ClienteId);
        if (cliente is null || !cliente.Activo) return ResultadoOperacion.Fallo("El cliente seleccionado no existe o está inactivo.");

        var esVenta = string.Equals(dto.TipoOperacion, "VentaDirecta", StringComparison.OrdinalIgnoreCase);
        var esAlquiler = string.Equals(dto.TipoOperacion, "ContratoAlquiler", StringComparison.OrdinalIgnoreCase);
        if (!esVenta && !esAlquiler)
            return ResultadoOperacion.Fallo("Tipo de operación inválido.");

        Equipo? equipo = null;
        if (dto.EquipoId.HasValue && dto.EquipoId.Value > 0)
        {
            equipo = await _equipos.ObtenerPorIdAsync(dto.EquipoId.Value);
            if (equipo is null) return ResultadoOperacion.Fallo("El equipo seleccionado no existe.");
        }
        else if (esAlquiler)
        {
            return ResultadoOperacion.Fallo("Un contrato de alquiler debe vincularse a un equipo registrado.");
        }

        // CA-06.2: Al registrar venta de equipo, guardar cobertura de 4 meses de mantenimiento
        DateTime? finCobertura = (esVenta && equipo is not null)
            ? dto.FechaOperacion.AddMonths(4)
            : null;

        // CA-06.3: Equipos bajo contrato de alquiler quedan habilitados para lecturas mensuales
        if (esAlquiler && equipo is not null)
        {
            equipo.ClienteId = dto.ClienteId;
            equipo.EnAlquiler = true;
            await _equipos.ActualizarAsync(equipo);
        }

        var operacion = new OperacionComercial
        {
            ClienteId = dto.ClienteId,
            EquipoId = equipo?.Id,
            TipoOperacion = esVenta ? "VentaDirecta" : "ContratoAlquiler",
            FechaOperacion = dto.FechaOperacion,
            MontoTotal = dto.MontoTotal,
            FechaFinCoberturaMantenimiento = finCobertura,
            Observaciones = dto.Observaciones?.Trim(),
            UsuarioId = usuarioActualId
        };

        await _comercial.AgregarOperacionAsync(operacion);
        await _bitacora.RegistrarAsync(usuarioActualId, "OperacionComercial", $"OP-{operacion.Id}", operacion.TipoOperacion,
            $"{operacion.TipoOperacion} registrada para {cliente.NombreCompleto} por ₡{operacion.MontoTotal:N2}.");

        var msgExtra = finCobertura.HasValue
            ? $" Cobertura de mantenimiento activa hasta {finCobertura.Value:dd/MM/yyyy} (4 meses)."
            : esAlquiler ? " Equipo habilitado para control de lecturas mensuales." : string.Empty;

        return ResultadoOperacion.Ok($"Operación comercial registrada.{msgExtra}");
    }
}
