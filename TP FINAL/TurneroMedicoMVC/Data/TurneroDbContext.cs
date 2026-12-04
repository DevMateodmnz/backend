// Autor: Javier Romano — Contexto de Entity Framework Core (tablas DbSet y datos semilla iniciales)
using Microsoft.EntityFrameworkCore;
using TurneroMedicoMVC.Models;

namespace TurneroMedicoMVC.Data;

public class TurneroDbContext : DbContext
{
    public TurneroDbContext(DbContextOptions<TurneroDbContext> options) : base(options)
    {
    }

    public DbSet<Doctor> Doctores { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Turno> Turnos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Nombre = "Dra. Laura Gomez", Especialidad = "Clinica" },
            new Doctor { Id = 2, Nombre = "Dr. Carlos Perez", Especialidad = "Cardiologia" }
        );

        modelBuilder.Entity<Paciente>().HasData(
            new Paciente { Id = 1, Nombre = "Ana Torres", Dni = "35123456" },
            new Paciente { Id = 2, Nombre = "Luis Sosa", Dni = "38987654" }
        );
    }
}
