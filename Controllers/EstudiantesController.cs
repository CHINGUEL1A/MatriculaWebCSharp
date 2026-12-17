using MatriculaWebCSharp.Data;
using MatriculaWebCSharp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatriculaWebCSharp.Controllers;

public class EstudiantesController : Controller
{
    private readonly AppDbContext _db;
    public EstudiantesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? buscar) =>
        View(await _db.Estudiantes.Where(e => string.IsNullOrEmpty(buscar) ||
            e.Dni.Contains(buscar) || e.NombreCompleto.Contains(buscar))
            .OrderBy(e => e.NombreCompleto).ToListAsync());

    public IActionResult Create() => View(new Estudiante());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Estudiante estudiante)
    {
        if (await _db.Estudiantes.AnyAsync(e => e.Dni == estudiante.Dni))
            ModelState.AddModelError(nameof(estudiante.Dni), "Ya existe un estudiante con este DNI.");
        if (!ModelState.IsValid) return View(estudiante);
        _db.Estudiantes.Add(estudiante);
        await _db.SaveChangesAsync();
        TempData["Ok"] = "Estudiante registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var e = await _db.Estudiantes.FindAsync(id);
        return e == null ? NotFound() : View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Estudiante estudiante)
    {
        if (id != estudiante.Id) return NotFound();
        if (await _db.Estudiantes.AnyAsync(e => e.Dni == estudiante.Dni && e.Id != id))
            ModelState.AddModelError(nameof(estudiante.Dni), "Ese DNI ya está registrado.");
        if (!ModelState.IsValid) return View(estudiante);
        _db.Update(estudiante);
        await _db.SaveChangesAsync();
        TempData["Ok"] = "Datos actualizados.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var e = await _db.Estudiantes.FindAsync(id);
        return e == null ? NotFound() : View(e);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var e = await _db.Estudiantes.FindAsync(id);
        if (e != null) { _db.Estudiantes.Remove(e); await _db.SaveChangesAsync(); }
        TempData["Ok"] = "Estudiante eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
