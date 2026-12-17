using System.ComponentModel.DataAnnotations;

namespace MatriculaWebCSharp.Models;

public class Estudiante
{
    public int Id { get; set; }
    [Required, StringLength(8, MinimumLength = 8), Display(Name = "DNI")]
    public string Dni { get; set; } = "";
    [Required, StringLength(100), Display(Name = "Nombres y apellidos")]
    public string NombreCompleto { get; set; } = "";
    [Required, EmailAddress]
    public string Correo { get; set; } = "";
    [Phone, Display(Name = "Teléfono")]
    public string? Telefono { get; set; }
    [Display(Name = "Ciclo")]
    [Range(1, 10)]
    public int Ciclo { get; set; } = 1;
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}
