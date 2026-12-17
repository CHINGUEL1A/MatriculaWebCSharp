using MatriculaWebCSharp.Data;
using MatriculaWebCSharp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MatriculaWebCSharp.Controllers;

public class MatriculasController : Controller
{
    private readonly AppDbContext _db;
    public MatriculasController(AppDbContext db) => _db = db;

    private async Task CargarListas()
    {
        ViewBag.Estudiantes = new SelectList(await _db.Estudiantes.OrderBy(e => e.NombreCompleto).ToListAsync(), "Id", "NombreCompleto");
        ViewBag.Cursos = new SelectList(await _db.Cursos.OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre");
    }

    public async Task<IActionResult> Index(string? buscar)
    {
        var q = _db.Matriculas.Include(m => m.Estudiante).Include(m => m.Curso).AsQueryable();
        if (!string.IsNullOrWhiteSpace(buscar))
            q = q.Where(m => m.Estudiante!.Dni.Contains(buscar) || m.Estudiante.NombreCompleto.Contains(buscar));
        return View(await q.OrderByDescending(m => m.Fecha).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await CargarListas();
        return View(new Matricula());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Matricula matricula)
    {
        ModelState.Remove(nameof(matricula.Estudiante));
        ModelState.Remove(nameof(matricula.Curso));
        var curso = await _db.Cursos.Include(c => c.Matriculas).FirstOrDefaultAsync(c => c.Id == matricula.CursoId);
        var estudianteExiste = await _db.Estudiantes.AnyAsync(e => e.Id == matricula.EstudianteId);
        if (!estudianteExiste) ModelState.AddModelError("", "Selecciona un estudiante válido.");
        if (curso == null) ModelState.AddModelError("", "Selecciona un curso válido.");
        else
        {
            if (curso.Matriculas.Any(m => m.EstudianteId == matricula.EstudianteId))
                ModelState.AddModelError("", "El estudiante ya está matriculado en este curso.");
            if (curso.Matriculas.Count >= curso.Vacantes)
                ModelState.AddModelError("", "El curso ya no tiene vacantes disponibles.");
        }
        if (!ModelState.IsValid)
        {
            await CargarListas();
            return View(matricula);
        }
        matricula.Fecha = DateTime.Now;
        matricula.Estado = "Registrada";
        _db.Matriculas.Add(matricula);
        await _db.SaveChangesAsync();
        TempData["Ok"] = "Matrícula registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
