// Autor: Mateo Dominguez — Configuracion de la aplicacion, registro de dependencias (AddScoped) y ruteo MVC
// Nota: La cadena de conexion DefaultConnection en appsettings.json fue configurada por Javier Romano.
using Microsoft.EntityFrameworkCore;
using TurneroMedicoMVC.Data;
using TurneroMedicoMVC.Mappers;
using TurneroMedicoMVC.Repositories;
using TurneroMedicoMVC.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<TurneroDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITurnoRepository, TurnoRepository>();
builder.Services.AddScoped<ITurnoService, TurnoService>();
builder.Services.AddScoped<TurnoMapper>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Turnos}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
