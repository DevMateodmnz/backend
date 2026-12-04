// Autor: Javier Romano — Modelo de entidad Doctor (tabla Doctores en la base de datos)
namespace TurneroMedicoMVC.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Especialidad { get; set; } = "";
}
