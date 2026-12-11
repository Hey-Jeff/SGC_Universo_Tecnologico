using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SGC.Abstracciones.Constantes;
using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Interfaces;
using SGC.UI.Extensions;

namespace SGC.UI.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Gestor + "," + Roles.ServicioCliente + "," + Roles.Analista)]
public class EquiposController : Controller
{
    private readonly IEquipoService _equipos;
    private readonly IClienteService _clientes;

    public EquiposController(IEquipoService equipos, IClienteService clientes)
    {
        _equipos = equipos;
        _clientes = clientes;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? filtro = null, int? clienteId = null)
    {
        ViewBag.Filtro = filtro;
        ViewBag.ClienteId = clienteId;
        var lista = await _equipos.ListarAsync(filtro, clienteId);
        return View(lista);
    }

    [HttpGet]
    public async Task<IActionResult> Ficha(int id, string? periodo = null)
    {
        ViewBag.Periodo = periodo;
        var ficha = await _equipos.ObtenerFichaAsync(id, periodo);
        if (ficha is null) return NotFound();
        return View(ficha);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Crear(int? clienteId = null)
    {
        await CargarCombosAsync(clienteId);
        return View(new EquipoCrearDto { ClienteId = clienteId ?? 0 });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Crear(EquipoCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(dto.ClienteId, dto.ModeloEquipoId);
            return View(dto);
        }

        var res = await _equipos.CrearAsync(dto, User.ObtenerId());
        if (!res.Exito)
        {
            ModelState.AddModelError(string.Empty, res.Mensaje);
            await CargarCombosAsync(dto.ClienteId, dto.ModeloEquipoId);
            return View(dto);
        }

        TempData["Exito"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Editar(int id)
    {
        var eq = await _equipos.ObtenerAsync(id);
        if (eq is null) return NotFound();

        await CargarCombosAsync(eq.ClienteId, eq.ModeloEquipoId);
        return View(new EquipoEditarDto
        {
            Id = eq.Id,
            ClienteId = eq.ClienteId,
            ModeloEquipoId = eq.ModeloEquipoId,
            Serie = eq.Serie,
            Ubicacion = eq.Ubicacion,
            Estado = eq.Estado,
            EnAlquiler = eq.EnAlquiler
        });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Editar(EquipoEditarDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(dto.ClienteId, dto.ModeloEquipoId);
            return View(dto);
        }

        var res = await _equipos.EditarAsync(dto, User.ObtenerId());
        if (!res.Exito)
        {
            ModelState.AddModelError(string.Empty, res.Mensaje);
            await CargarCombosAsync(dto.ClienteId, dto.ModeloEquipoId);
            return View(dto);
        }

        TempData["Exito"] = res.Mensaje;
        return RedirectToAction(nameof(Ficha), new { id = dto.Id });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> RegistrarLectura(LecturaMensualCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Datos de lectura inválidos. Verifique el período (YYYY-MM) y el contador.";
            return RedirectToAction(nameof(Ficha), new { id = dto.EquipoId });
        }

        var res = await _equipos.RegistrarLecturaAsync(dto, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Ficha), new { id = dto.EquipoId });
    }

    private async Task CargarCombosAsync(int? clienteSeleccionado = null, int? modeloSeleccionado = null)
    {
        var clientes = await _clientes.ListarAsync();
        var modelos = await _equipos.ListarModelosAsync();

        ViewBag.Clientes = new SelectList(
            clientes.Where(c => c.Activo).Select(c => new { c.Id, Texto = $"{c.Identificacion} - {c.NombreCompleto}" }),
            "Id", "Texto", clienteSeleccionado);

        ViewBag.Modelos = new SelectList(
            modelos, "Id", "NombreCompleto", modeloSeleccionado);
    }
}
