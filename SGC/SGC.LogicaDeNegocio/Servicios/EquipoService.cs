using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;
using SGC.Abstracciones.Interfaces;

namespace SGC.LogicaDeNegocio.Servicios;

public class EquipoService : IEquipoService
{
    private static readonly HashSet<string> EstadosValidos = new(StringComparer.OrdinalIgnoreCase)
        { "Operativo", "Mantenimiento", "Inactivo" };

    private readonly IEquipoRepositorio _equipos;
    private readonly ILecturaMensualRepositorio _lecturas;
    private readonly IClienteRepositorio _clientes;
    private readonly IBitacoraService _bitacora;

    public EquipoService(
        IEquipoRepositorio equipos,
        ILecturaMensualRepositorio lecturas,
        IClienteRepositorio clientes,
        IBitacoraService bitacora)
    {
        _equipos = equipos;
        _lecturas = lecturas;
        _clientes = clientes;
        _bitacora = bitacora;
    }

    public async Task<IReadOnlyList<EquipoDto>> ListarAsync(string? filtro = null, int? clienteId = null)
    {
        var lista = await _equipos.ObtenerTodosAsync(filtro, clienteId);
        return lista.Select(ADto).ToList();
    }

    public async Task<EquipoDto?> ObtenerAsync(int id)
    {
        var eq = await _equipos.ObtenerPorIdAsync(id);
        return eq is null ? null : ADto(eq);
    }

    public async Task<EquipoFichaDto?> ObtenerFichaAsync(int id, string? periodoFiltro = null)
    {
        var eq = await _equipos.ObtenerPorIdAsync(id);
        if (eq is null) return null;

        var lecturas = await ListarLecturasAsync(id, periodoFiltro);
        return new EquipoFichaDto
        {
            Equipo = ADto(eq),
            Lecturas = lecturas
        };
    }

    public async Task<IReadOnlyList<ModeloEquipoDto>> ListarModelosAsync()
    {
        var modelos = await _equipos.ObtenerModelosActivosAsync();
        return modelos.Select(m => new ModeloEquipoDto
        {
            Id = m.Id,
            Marca = m.Marca,
            Modelo = m.Modelo
        }).ToList();
    }

    public async Task<ResultadoOperacion> CrearAsync(EquipoCrearDto dto, int usuarioActualId)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(dto.ClienteId);
        if (cliente is null || !cliente.Activo)
            return ResultadoOperacion.Fallo("Debe seleccionar un cliente activo válido.");

        if (!EstadosValidos.Contains(dto.Estado))
            return ResultadoOperacion.Fallo("El estado del equipo no es válido.");

        var serie = string.IsNullOrWhiteSpace(dto.Serie) ? null : dto.Serie.Trim().ToUpperInvariant();
        if (serie is not null && await _equipos.ExisteSerieAsync(serie))
            return ResultadoOperacion.Fallo($"Ya existe un equipo registrado con el serial {serie}.");

        var equipo = new Equipo
        {
            ClienteId = dto.ClienteId,
            ModeloEquipoId = dto.ModeloEquipoId,
            Serie = serie,
            Ubicacion = dto.Ubicacion.Trim(),
            Estado = dto.Estado.Trim(),
            EnAlquiler = dto.EnAlquiler,
            FechaRegistro = DateTime.UtcNow
        };

        await _equipos.AgregarAsync(equipo);
        await _bitacora.RegistrarAsync(usuarioActualId, "Equipo", $"EQ-{equipo.Id}", "Crear",
            $"Se registra equipo (Serie: {serie ?? "S/N"}) para el cliente {cliente.NombreCompleto}.");

        return ResultadoOperacion.Ok("Equipo registrado correctamente.");
    }

    public async Task<ResultadoOperacion> EditarAsync(EquipoEditarDto dto, int usuarioActualId)
    {
        var equipo = await _equipos.ObtenerPorIdAsync(dto.Id);
        if (equipo is null)
            return ResultadoOperacion.Fallo("El equipo no existe.");

        var cliente = await _clientes.ObtenerPorIdAsync(dto.ClienteId);
        if (cliente is null)
            return ResultadoOperacion.Fallo("El cliente seleccionado no existe.");

        if (!EstadosValidos.Contains(dto.Estado))
            return ResultadoOperacion.Fallo("El estado del equipo no es válido.");

        var serie = string.IsNullOrWhiteSpace(dto.Serie) ? null : dto.Serie.Trim().ToUpperInvariant();
        if (serie is not null && await _equipos.ExisteSerieAsync(serie, dto.Id))
            return ResultadoOperacion.Fallo($"Ya existe otro equipo registrado con el serial {serie}.");

        equipo.ClienteId = dto.ClienteId;
        equipo.ModeloEquipoId = dto.ModeloEquipoId;
        equipo.Serie = serie;
        equipo.Ubicacion = dto.Ubicacion.Trim();
        equipo.Estado = dto.Estado.Trim();
        equipo.EnAlquiler = dto.EnAlquiler;

        await _equipos.ActualizarAsync(equipo);
        await _bitacora.RegistrarAsync(usuarioActualId, "Equipo", $"EQ-{equipo.Id}", "Editar",
            $"Se actualiza equipo EQ-{equipo.Id}. Ubicación: {equipo.Ubicacion}, Estado: {equipo.Estado}.");

        return ResultadoOperacion.Ok("Equipo actualizado correctamente.");
    }

    public async Task<ResultadoOperacion> CambiarEstadoAsync(int id, string nuevoEstado, int usuarioActualId)
    {
        var equipo = await _equipos.ObtenerPorIdAsync(id);
        if (equipo is null) return ResultadoOperacion.Fallo("El equipo no existe.");
        if (!EstadosValidos.Contains(nuevoEstado)) return ResultadoOperacion.Fallo("Estado no permitido.");

        var anterior = equipo.Estado;
        equipo.Estado = nuevoEstado;
        await _equipos.ActualizarAsync(equipo);

        await _bitacora.RegistrarAsync(usuarioActualId, "Equipo", $"EQ-{equipo.Id}", "CambioEstado",
            $"Estado cambiado de {anterior} a {nuevoEstado}.");

        return ResultadoOperacion.Ok($"Estado del equipo actualizado a {nuevoEstado}.");
    }

    public async Task<ResultadoOperacion> RegistrarLecturaAsync(LecturaMensualCrearDto dto, int usuarioActualId)
    {
        var equipo = await _equipos.ObtenerPorIdAsync(dto.EquipoId);
        if (equipo is null)
            return ResultadoOperacion.Fallo("El equipo no existe.");

        if (!equipo.EnAlquiler)
            return ResultadoOperacion.Fallo("Solo se pueden registrar lecturas mensuales a equipos bajo contrato de alquiler.");

        var periodo = dto.Periodo.Trim();
        if (await _lecturas.ExistePeriodoAsync(dto.EquipoId, periodo))
            return ResultadoOperacion.Fallo($"Ya existe una lectura registrada para el período {periodo}.");

        var ultima = await _lecturas.ObtenerUltimaLecturaAsync(dto.EquipoId);
        if (ultima is not null && dto.ValorContador < ultima.ValorContador)
        {
            return ResultadoOperacion.Fallo(
                $"La lectura actual ({dto.ValorContador}) no puede ser inferior a la lectura anterior ({ultima.ValorContador} en {ultima.Periodo}).");
        }

        var lectura = new LecturaMensual
        {
            EquipoId = dto.EquipoId,
            Periodo = periodo,
            ValorContador = dto.ValorContador,
            FechaRegistro = DateTime.UtcNow,
            UsuarioRegistroId = usuarioActualId
        };

        await _lecturas.AgregarAsync(lectura);
        await _bitacora.RegistrarAsync(usuarioActualId, "LecturaMensual", $"EQ-{equipo.Id}/{periodo}", "Registrar",
            $"Lectura registrada para EQ-{equipo.Id} ({periodo}): {dto.ValorContador}.");

        return ResultadoOperacion.Ok("Lectura mensual registrada correctamente.");
    }

    public async Task<IReadOnlyList<LecturaMensualDto>> ListarLecturasAsync(int equipoId, string? periodo = null)
    {
        var lista = await _lecturas.ObtenerPorEquipoAsync(equipoId, periodo);
        return lista.Select(l => new LecturaMensualDto
        {
            Id = l.Id,
            EquipoId = l.EquipoId,
            EquipoResumen = $"{l.Equipo.ModeloEquipo.Marca} {l.Equipo.ModeloEquipo.Modelo} ({l.Equipo.Serie ?? "S/N"})",
            ClienteNombre = l.Equipo.Cliente.NombreCompleto,
            Periodo = l.Periodo,
            ValorContador = l.ValorContador,
            FechaRegistro = l.FechaRegistro,
            UsuarioNombre = l.UsuarioRegistro?.Nombre ?? "Sistema"
        }).ToList();
    }

    private static EquipoDto ADto(Equipo e) => new()
    {
        Id = e.Id,
        ClienteId = e.ClienteId,
        ClienteNombre = e.Cliente?.NombreCompleto ?? string.Empty,
        ClienteIdentificacion = e.Cliente?.Identificacion ?? string.Empty,
        ModeloEquipoId = e.ModeloEquipoId,
        Marca = e.ModeloEquipo?.Marca ?? "Canon",
        Modelo = e.ModeloEquipo?.Modelo ?? string.Empty,
        Serie = e.Serie,
        Ubicacion = e.Ubicacion,
        Estado = e.Estado,
        EnAlquiler = e.EnAlquiler,
        FechaRegistro = e.FechaRegistro
    };
}
