using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGC.Abstracciones.Constantes;
using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Interfaces;
using SGC.UI.Extensions;

namespace SGC.UI.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.ServicioCliente + "," + Roles.Analista)]
public class ComercialController : Controller
{
    private readonly IComercialService _comercial;
    private readonly IClienteService _clientes;
    private readonly IEquipoService _equipos;
    private readonly IInventarioService _inventario;

    public ComercialController(
        IComercialService comercial,
        IClienteService clientes,
        IEquipoService equipos,
        IInventarioService inventario)
    {
        _comercial = comercial;
        _clientes = clientes;
        _equipos = equipos;
        _inventario = inventario;
    }

    [HttpGet]
    public async Task<IActionResult> Cotizaciones(string? estado = null)
    {
        ViewBag.Estado = estado;
        return View(await _comercial.ListarCotizacionesAsync(estado));
    }

    [HttpGet]
    [Authorize(Roles = Roles.Administrador + "," + Roles.ServicioCliente)]
    public async Task<IActionResult> CrearCotizacion()
    {
        ViewBag.Clientes = await _clientes.ListarAsync();
        ViewBag.Articulos = await _inventario.ListarArticulosAsync(soloActivos: true);
        return View(new CotizacionCrearDto());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.ServicioCliente)]
    public async Task<IActionResult> CrearCotizacion(CotizacionCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clientes = await _clientes.ListarAsync();
            ViewBag.Articulos = await _inventario.ListarArticulosAsync(soloActivos: true);
            return View(dto);
        }
        var res = await _comercial.CrearCotizacionAsync(dto, User.ObtenerId());
        if (!res.Exito)
        {
            ModelState.AddModelError(string.Empty, res.Mensaje);
            ViewBag.Clientes = await _clientes.ListarAsync();
            ViewBag.Articulos = await _inventario.ListarArticulosAsync(soloActivos: true);
            return View(dto);
        }

        TempData["Exito"] = res.Mensaje;
        return RedirectToAction(nameof(Cotizaciones));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.ServicioCliente)]
    public async Task<IActionResult> CambiarEstadoCotizacion(int id, string nuevoEstado)
    {
        var res = await _comercial.CambiarEstadoCotizacionAsync(id, nuevoEstado, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Cotizaciones));
    }

    [HttpGet]
    public async Task<IActionResult> Operaciones(string? tipo = null)
    {
        ViewBag.Tipo = tipo;
        ViewBag.Clientes = await _clientes.ListarAsync();
        ViewBag.Equipos = await _equipos.ListarAsync();
        return View(await _comercial.ListarOperacionesAsync(tipo));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador + "," + Roles.ServicioCliente)]
    public async Task<IActionResult> RegistrarOperacion(OperacionComercialCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Datos de operación comercial inválidos.";
            return RedirectToAction(nameof(Operaciones));
        }

        var res = await _comercial.RegistrarOperacionAsync(dto, User.ObtenerId());
        TempData[res.Exito ? "Exito" : "Error"] = res.Mensaje;
        return RedirectToAction(nameof(Operaciones));
    }
}
