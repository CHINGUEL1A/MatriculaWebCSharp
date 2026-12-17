using MatriculaWebCSharp.Data;
using MatriculaWebCSharp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatriculaWebCSharp.Controllers;

public class CursosController : Controller
{
    private readonly AppDbContext _db;
    public CursosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Cursos.Include(c => c.Matriculas).OrderBy(c => c.Codigo).ToListAsync());

    public IActionResult Create() => View(new Curso());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Curso curso)
    {
        if (await _db.Cursos.AnyAsync(c => c.Codigo == curso.Codigo))
            ModelState.AddModelError(nameof(curso.Codigo), "El código ya existe.");
        if (!ModelState.IsValid) return View(curso);
        _db.Cursos.Add(curso);
        await _db.SaveChangesAsync();
        TempData["Ok"] = "Curso creado.";
        return RedirectToAction(nameof(Index));
    }
}
