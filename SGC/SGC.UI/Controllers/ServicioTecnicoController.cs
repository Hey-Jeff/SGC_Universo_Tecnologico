using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGC.Abstracciones.Constantes;
using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Interfaces;
using SGC.UI.Extensions;

namespace SGC.UI.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Gestor + "," + Roles.ServicioCliente + "," + Roles.Analista)]
public class ServicioTecnicoController : Controller
{
    private readonly IServicioTecnicoService _servicio;
    private readonly IClienteService _clientes;
    private readonly IEquipoService _equipos;
    private readonly IInventarioService _inventario;
    private readonly IUsuarioService _usuarios;

    public ServicioTecnicoController(
        IServicioTecnicoService servicio,
        IClienteService clientes,
        IEquipoService equipos,
        IInventarioService inventario,
        IUsuarioService usuarios)
    {
        _servicio = servicio;
        _clientes = clientes;
        _equipos = equipos;
        _inventario = inventario;
        _usuarios = usuarios;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? estado = null)
    {
        ViewBag.Estado = estado;
        ViewBag.Clientes = await _clientes.ListarAsync();
        ViewBag.Equipos = await _equipos.ListarAsync();
        ViewBag.Tecnicos = await _usuarios.ListarAsync();
        return View(await _servicio.ListarSolicitudesAsync(estado));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor + "," + Roles.ServicioCliente)]
    public async Task<IActionResult> CrearSolicitud(SolicitudServicioCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Complete cliente, equipo y descripción del problema.";
            return RedirectToAction(nameof(Index));
        }

        var res = await _servicio.CrearSolicitudAsync(dto, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> ActualizarDiagnostico(int id, string diagnostico, int? tecnicoAsignadoId, DateTime? fechaAtencion, string estado)
    {
        var res = await _servicio.ActualizarDiagnosticoAsync(id, diagnostico, tecnicoAsignadoId, fechaAtencion, estado, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Ordenes(int? equipoId = null)
    {
        ViewBag.EquipoId = equipoId;
        ViewBag.Solicitudes = await _servicio.ListarSolicitudesAsync();
        ViewBag.Tecnicos = await _usuarios.ListarAsync();
        return View(await _servicio.ListarOrdenesAsync(equipoId));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> CrearOrden(OrdenTrabajoCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Seleccione una solicitud y un responsable válidos.";
            return RedirectToAction(nameof(Ordenes));
        }
        var res = await _servicio.CrearOrdenAsync(dto, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Ordenes));
    }

    [HttpGet]
    public async Task<IActionResult> DetalleOrden(int id)
    {
        var orden = await _servicio.ObtenerOrdenAsync(id);
        if (orden is null) return NotFound();

        ViewBag.Repuestos = await _inventario.ListarArticulosAsync(soloActivos: true);
        return View(orden);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> AgregarAvance(int id, string avance, int minutosAdicionales)
    {
        var res = await _servicio.AgregarAvanceAsync(id, avance, minutosAdicionales, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(DetalleOrden), new { id });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> AgregarRepuesto(int id, int articuloId, int cantidad)
    {
        var res = await _servicio.AgregarRepuestoOrdenAsync(id, articuloId, cantidad, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(DetalleOrden), new { id });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> CambiarEstadoAjax(int id, string nuevoEstado)
    {
        var res = await _servicio.CambiarEstadoOrdenAsync(id, nuevoEstado, User.ObtenerId());
        return Json(new { exito = res.Exito, mensaje = res.Mensaje, estado = nuevoEstado });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> CerrarOrden(int id)
    {
        var res = await _servicio.CerrarOrdenAsync(id, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(DetalleOrden), new { id });
    }
}
