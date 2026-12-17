using System.ComponentModel.DataAnnotations;

namespace MatriculaWebCSharp.Models;

public class Matricula
{
    public int Id { get; set; }
    [Display(Name = "Estudiante")]
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
    [Display(Name = "Curso")]
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    [Display(Name = "Fecha de matrícula")]
    public DateTime Fecha { get; set; } = DateTime.Now;
    [StringLength(20)]
    public string Estado { get; set; } = "Registrada";
}
