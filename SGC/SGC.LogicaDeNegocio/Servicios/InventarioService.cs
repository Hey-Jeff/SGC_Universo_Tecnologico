using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.LogicaDeNegocio.Servicios;

public class InventarioService : IInventarioService
{
    private readonly IArticuloRepositorio _articulos;
    private readonly IEquipoRepositorio _equipos;
    private readonly IMovimientoInventarioRepositorio _movimientos;
    private readonly IBitacoraService _bitacora;
    private readonly ITransaccionSgc _transaccion;

    public InventarioService(
        IArticuloRepositorio articulos,
        IEquipoRepositorio equipos,
        IMovimientoInventarioRepositorio movimientos,
        IBitacoraService bitacora,
        ITransaccionSgc transaccion)
    {
        _articulos = articulos;
        _equipos = equipos;
        _movimientos = movimientos;
        _bitacora = bitacora;
        _transaccion = transaccion;
    }

    public async Task<IReadOnlyList<ArticuloDto>> ListarArticulosAsync(string? filtro = null, bool soloActivos = false)
    {
        var lista = await _articulos.ObtenerTodosAsync(filtro, soloActivos);
        return lista.Select(ADto).ToList();
    }

    public async Task<ArticuloDto?> ObtenerArticuloAsync(int id)
    {
        var art = await _articulos.ObtenerPorIdAsync(id);
        return art is null ? null : ADto(art);
    }

    public async Task<ResultadoOperacion> CrearArticuloAsync(ArticuloCrearDto dto, int usuarioActualId)
    {
        var codigo = dto.Codigo.Trim().ToUpperInvariant();
        if (await _articulos.ExisteCodigoAsync(codigo))
            return ResultadoOperacion.Fallo($"Ya existe un artículo con el código {codigo}.");

        var modelos = await _equipos.ObtenerModelosActivosAsync();
        if (dto.ModelosCompatiblesIds.Except(modelos.Select(m => m.Id)).Any())
            return ResultadoOperacion.Fallo("Seleccione modelos de equipo válidos y activos.");

        var articulo = new Articulo
        {
            Codigo = codigo,
            Descripcion = dto.Descripcion.Trim(),
            Tipo = dto.Tipo.Trim(),
            Costo = dto.Costo,
            StockActual = 0,
            StockMinimo = dto.StockMinimo,
            Activo = true
        };

        foreach (var modeloId in dto.ModelosCompatiblesIds.Distinct())
        {
            articulo.Compatibilidades.Add(new CompatibilidadRepuesto { ModeloEquipoId = modeloId });
        }

        await _articulos.AgregarAsync(articulo);
        await _bitacora.RegistrarAsync(usuarioActualId, "Articulo", articulo.Codigo, "Crear",
            $"Se crea artículo {articulo.Codigo} - {articulo.Descripcion} ({articulo.Tipo}).");

        return ResultadoOperacion.Ok("Artículo creado correctamente.");
    }

    public async Task<ResultadoOperacion> EditarArticuloAsync(ArticuloEditarDto dto, int usuarioActualId)
    {
        var articulo = await _articulos.ObtenerPorIdAsync(dto.Id);
        if (articulo is null) return ResultadoOperacion.Fallo("El artículo no existe.");

        var codigo = dto.Codigo.Trim().ToUpperInvariant();
        if (await _articulos.ExisteCodigoAsync(codigo, dto.Id))
            return ResultadoOperacion.Fallo($"Ya existe otro artículo con el código {codigo}.");

        var modelos = await _equipos.ObtenerModelosActivosAsync();
        if (dto.ModelosCompatiblesIds.Except(modelos.Select(m => m.Id).Concat(articulo.Compatibilidades.Select(c => c.ModeloEquipoId))).Any())
            return ResultadoOperacion.Fallo("Seleccione modelos de equipo válidos y activos.");

        articulo.Codigo = codigo;
        articulo.Descripcion = dto.Descripcion.Trim();
        articulo.Tipo = dto.Tipo.Trim();
        articulo.Costo = dto.Costo;
        articulo.StockMinimo = dto.StockMinimo;
        articulo.Activo = dto.Activo;

        var seleccionados = dto.ModelosCompatiblesIds.Distinct().ToHashSet();
        foreach (var existente in articulo.Compatibilidades.Where(c => !seleccionados.Contains(c.ModeloEquipoId)).ToList())
            articulo.Compatibilidades.Remove(existente);
        foreach (var modeloId in seleccionados.Except(articulo.Compatibilidades.Select(c => c.ModeloEquipoId)))
        {
            articulo.Compatibilidades.Add(new CompatibilidadRepuesto { ArticuloId = articulo.Id, ModeloEquipoId = modeloId });
        }

        await _articulos.ActualizarAsync(articulo);
        await _bitacora.RegistrarAsync(usuarioActualId, "Articulo", articulo.Codigo, "Editar",
            $"Se actualiza artículo {articulo.Codigo}.");

        return ResultadoOperacion.Ok("Artículo actualizado correctamente.");
    }

    public async Task<ResultadoOperacion> InactivarArticuloAsync(int id, int usuarioActualId)
    {
        var articulo = await _articulos.ObtenerPorIdAsync(id);
        if (articulo is null) return ResultadoOperacion.Fallo("El artículo no existe.");
        if (!articulo.Activo) return ResultadoOperacion.Fallo("El artículo ya se encuentra inactivo.");

        articulo.Activo = false;
        await _articulos.ActualizarAsync(articulo);
        await _bitacora.RegistrarAsync(usuarioActualId, "Articulo", articulo.Codigo, "Inactivar",
            $"Se inactiva el artículo {articulo.Codigo} en el catálogo.");

        return ResultadoOperacion.Ok("Artículo inactivado correctamente.");
    }

    public Task<ResultadoOperacion> RegistrarMovimientoAsync(MovimientoInventarioCrearDto dto, int usuarioActualId) =>
        _transaccion.EjecutarAsync(() => RegistrarMovimientoAsyncInternoAsync(dto, usuarioActualId));

    private async Task<ResultadoOperacion> RegistrarMovimientoAsyncInternoAsync(MovimientoInventarioCrearDto dto, int usuarioActualId)
    {
        if (dto.Cantidad <= 0 || string.IsNullOrWhiteSpace(dto.Motivo) || dto.Motivo.Trim().Length > 200)
            return ResultadoOperacion.Fallo("Indique una cantidad positiva y un motivo válido (máximo 200 caracteres).");
        var articulo = await _articulos.ObtenerPorIdAsync(dto.ArticuloId);
        if (articulo is null) return ResultadoOperacion.Fallo("El artículo no existe.");
        if (!articulo.Activo) return ResultadoOperacion.Fallo("No se pueden registrar movimientos sobre un artículo inactivo.");

        var esEntrada = string.Equals(dto.Tipo, "Entrada", StringComparison.OrdinalIgnoreCase);
        var esSalida = string.Equals(dto.Tipo, "Salida", StringComparison.OrdinalIgnoreCase);

        if (!esEntrada && !esSalida)
            return ResultadoOperacion.Fallo("Tipo de movimiento inválido (use Entrada o Salida).");

        if (esSalida && articulo.StockActual < dto.Cantidad)
            return ResultadoOperacion.Fallo($"Existencias insuficientes. Saldo disponible: {articulo.StockActual}.");

        if (esEntrada && articulo.StockActual > int.MaxValue - dto.Cantidad)
            return ResultadoOperacion.Fallo("La cantidad excede el límite de existencias.");

        articulo.StockActual = esEntrada
            ? articulo.StockActual + dto.Cantidad
            : articulo.StockActual - dto.Cantidad;

        var mov = new MovimientoInventario
        {
            ArticuloId = articulo.Id,
            Tipo = esEntrada ? "Entrada" : "Salida",
            Cantidad = dto.Cantidad,
            Motivo = dto.Motivo.Trim(),
            Fecha = DateTime.UtcNow,
            UsuarioId = usuarioActualId
        };

        await _movimientos.AgregarAsync(mov);
        await _articulos.ActualizarAsync(articulo);

        await _bitacora.RegistrarAsync(usuarioActualId, "MovimientoInventario", articulo.Codigo, mov.Tipo,
            $"{mov.Tipo} de {mov.Cantidad} u. en {articulo.Codigo}. Nuevo saldo: {articulo.StockActual}. Motivo: {mov.Motivo}");

        var alerta = articulo.StockActual < articulo.StockMinimo
            ? $" ¡Alerta: stock bajo ({articulo.StockActual} < mínimo {articulo.StockMinimo})!"
            : string.Empty;

        return ResultadoOperacion.Ok($"Movimiento registrado. Saldo actual: {articulo.StockActual}.{alerta}");
    }

    public async Task<IReadOnlyList<MovimientoInventarioDto>> ListarMovimientosAsync(int? articuloId = null)
    {
        var lista = await _movimientos.ObtenerRecientesAsync(articuloId);
        return lista.Select(m => new MovimientoInventarioDto
        {
            Id = m.Id,
            CodigoArticulo = m.Articulo.Codigo,
            DescripcionArticulo = m.Articulo.Descripcion,
            Tipo = m.Tipo,
            Cantidad = m.Cantidad,
            Motivo = m.Motivo,
            Fecha = m.Fecha,
            UsuarioNombre = m.Usuario?.Nombre ?? "Sistema"
        }).ToList();
    }

    private static ArticuloDto ADto(Articulo a) => new()
    {
        Id = a.Id,
        Codigo = a.Codigo,
        Descripcion = a.Descripcion,
        Tipo = a.Tipo,
        Costo = a.Costo,
        StockActual = a.StockActual,
        StockMinimo = a.StockMinimo,
        Activo = a.Activo,
        ModelosCompatiblesIds = a.Compatibilidades.Select(c => c.ModeloEquipoId).ToList(),
        ModelosCompatiblesNombres = a.Compatibilidades
            .Where(c => c.ModeloEquipo is not null)
            .Select(c => $"{c.ModeloEquipo.Marca} {c.ModeloEquipo.Modelo}")
            .ToList()
    };
}
