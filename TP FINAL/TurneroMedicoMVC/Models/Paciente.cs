// Autor: Javier Romano — Modelo de entidad Paciente (tabla Pacientes en la base de datos)
namespace TurneroMedicoMVC.Models;

public class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Dni { get; set; } = "";
}
