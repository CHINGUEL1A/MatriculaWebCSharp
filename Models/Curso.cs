using System.ComponentModel.DataAnnotations;

namespace MatriculaWebCSharp.Models;

public class Curso
{
    public int Id { get; set; }
    [Required, StringLength(10), Display(Name = "Código")]
    public string Codigo { get; set; } = "";
    [Required, StringLength(100), Display(Name = "Nombre del curso")]
    public string Nombre { get; set; } = "";
    [Range(1, 8)]
    public int Creditos { get; set; } = 3;
    [Range(1, 200)]
    public int Vacantes { get; set; } = 30;
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}
