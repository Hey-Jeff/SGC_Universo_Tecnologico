using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGC.Abstracciones.Constantes;
using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Interfaces;
using SGC.UI.Extensions;

namespace SGC.UI.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Gestor + "," + Roles.ServicioCliente + "," + Roles.Analista)]
public class InventarioController : Controller
{
    private readonly IInventarioService _inventario;
    private readonly IEquipoService _equipos;

    public InventarioController(IInventarioService inventario, IEquipoService equipos)
    {
        _inventario = inventario;
        _equipos = equipos;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? filtro = null)
    {
        ViewBag.Filtro = filtro;
        var articulos = await _inventario.ListarArticulosAsync(filtro);
        return View(articulos);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Crear()
    {
        ViewBag.Modelos = await _equipos.ListarModelosAsync();
        return View(new ArticuloCrearDto());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Crear(ArticuloCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Modelos = await _equipos.ListarModelosAsync();
            return View(dto);
        }

        var res = await _inventario.CrearArticuloAsync(dto, User.ObtenerId());
        if (!res.Exito)
        {
            ModelState.AddModelError(string.Empty, res.Mensaje);
            ViewBag.Modelos = await _equipos.ListarModelosAsync();
            return View(dto);
        }

        TempData["Exito"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Editar(int id)
    {
        var art = await _inventario.ObtenerArticuloAsync(id);
        if (art is null) return NotFound();

        ViewBag.Modelos = await _equipos.ListarModelosAsync();
        return View(new ArticuloEditarDto
        {
            Id = art.Id,
            Codigo = art.Codigo,
            Descripcion = art.Descripcion,
            Tipo = art.Tipo,
            Costo = art.Costo,
            StockMinimo = art.StockMinimo,
            Activo = art.Activo,
            ModelosCompatiblesIds = art.ModelosCompatiblesIds
        });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Editar(ArticuloEditarDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Modelos = await _equipos.ListarModelosAsync();
            return View(dto);
        }

        var res = await _inventario.EditarArticuloAsync(dto, User.ObtenerId());
        if (!res.Exito)
        {
            ModelState.AddModelError(string.Empty, res.Mensaje);
            ViewBag.Modelos = await _equipos.ListarModelosAsync();
            return View(dto);
        }

        TempData["Exito"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> Inactivar(int id)
    {
        var res = await _inventario.InactivarArticuloAsync(id, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Movimientos(int? articuloId = null)
    {
        ViewBag.Articulos = await _inventario.ListarArticulosAsync(soloActivos: true);
        ViewBag.ArticuloId = articuloId;
        var historial = await _inventario.ListarMovimientosAsync(articuloId);
        return View(historial);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.Gestor)]
    public async Task<IActionResult> RegistrarMovimiento(MovimientoInventarioCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Datos de movimiento inválidos.";
            return RedirectToAction(nameof(Movimientos));
        }

        var res = await _inventario.RegistrarMovimientoAsync(dto, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Movimientos));
    }
}
