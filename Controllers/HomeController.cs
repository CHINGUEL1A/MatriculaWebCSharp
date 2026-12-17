using MatriculaWebCSharp.Data;
using Microsoft.AspNetCore.Mvc;

namespace MatriculaWebCSharp.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public IActionResult Index()
    {
        ViewBag.Estudiantes = _db.Estudiantes.Count();
        ViewBag.Cursos = _db.Cursos.Count();
        ViewBag.Matriculas = _db.Matriculas.Count();
        ViewBag.Ultimas = _db.Matriculas.OrderByDescending(m => m.Fecha)
            .Take(5).Select(m => new {
                Estudiante = m.Estudiante!.NombreCompleto,
                Curso = m.Curso!.Nombre,
                Fecha = m.Fecha
            }).ToList();
        return View();
    }
}
