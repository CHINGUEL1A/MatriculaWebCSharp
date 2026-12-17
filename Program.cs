using MatriculaWebCSharp.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Cursos.Any())
    {
        db.Cursos.AddRange(
            new MatriculaWebCSharp.Models.Curso { Codigo = "CS101", Nombre = "Fundamentos de C#", Creditos = 4, Vacantes = 30 },
            new MatriculaWebCSharp.Models.Curso { Codigo = "BD201", Nombre = "Base de Datos", Creditos = 4, Vacantes = 25 },
            new MatriculaWebCSharp.Models.Curso { Codigo = "WEB301", Nombre = "Desarrollo Web", Creditos = 3, Vacantes = 20 }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
