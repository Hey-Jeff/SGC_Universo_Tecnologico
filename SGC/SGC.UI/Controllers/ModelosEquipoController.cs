using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGC.Abstracciones.Constantes;
using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Interfaces;
using SGC.UI.Extensions;

namespace SGC.UI.Controllers;

[Authorize(Roles = Roles.Administrador)]
[AutoValidateAntiforgeryToken]
public sealed class ModelosEquipoController : Controller
{
    private readonly IModeloEquipoService _service;
    public ModelosEquipoController(IModeloEquipoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Index(string? filtro = null, bool? activo = null)
    {
        ViewBag.Filtro = filtro;
        ViewBag.Activo = activo;
        return View(await _service.ListarAsync(filtro, activo));
    }

    [HttpGet]
    public IActionResult Crear() => View(new ModeloEquipoFormularioDto());

    [HttpPost]
    public async Task<IActionResult> Crear(ModeloEquipoFormularioDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        var resultado = await _service.CrearAsync(dto, User.ObtenerId());
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(dto);
        }
        TempData["Exito"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var dto = await _service.ObtenerAsync(id);
        return dto is null ? NotFound() : View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(ModeloEquipoFormularioDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        var resultado = await _service.EditarAsync(dto, User.ObtenerId());
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(dto);
        }
        TempData["Exito"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        if (!ModelState.IsValid || id <= 0) return BadRequest();
        var resultado = await _service.CambiarEstadoAsync(id, activo, User.ObtenerId());
        TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
