// Autor: Mateo Dominguez — Controlador MVC que recibe peticiones HTTP y delega la logica en ITurnoService
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TurneroMedicoMVC.DTOs;
using TurneroMedicoMVC.Services;

namespace TurneroMedicoMVC.Controllers;

public class TurnosController : Controller
{
    private readonly ITurnoService _service;

    public TurnosController(ITurnoService service)
    {
        _service = service;
    }

    private void CargarListas()
    {
        ViewBag.Doctores = new SelectList(_service.ListarDoctores(), "Id", "Nombre");
        ViewBag.Pacientes = new SelectList(_service.ListarPacientes(), "Id", "Nombre");
    }

    public IActionResult Index()
    {
        List<TurnoListDto> lista = _service.ListarTurnos();
        return View(lista);
    }

    public IActionResult Create()
    {
        CargarListas();
        TurnoCreateDto modelo = new TurnoCreateDto();
        modelo.Horario = DateTime.Today.AddDays(1).AddHours(9);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TurnoCreateDto dto)
    {
        string? error = _service.CrearTurno(dto);
        if (error != null)
        {
            ViewBag.Error = error;
            CargarListas();
            return View(dto);
        }

        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        TurnoEditDto? dto = _service.BuscarParaEditar(id);
        if (dto == null) return NotFound();

        CargarListas();
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(TurnoEditDto dto)
    {
        string? error = _service.EditarTurno(dto);
        if (error != null)
        {
            ViewBag.Error = error;
            CargarListas();
            return View(dto);
        }

        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        TurnoListDto? detalle = _service.BuscarDetalle(id);
        if (detalle == null) return NotFound();

        return View(detalle);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _service.EliminarTurno(id);
        return RedirectToAction("Index");
    }
}
