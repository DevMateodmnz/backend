// Autor: Javier Romano — Modelo de entidad Turno con claves foraneas DoctorId y PacienteId
namespace TurneroMedicoMVC.Models;

public class Turno
{
    public int Id { get; set; }
    public DateTime Horario { get; set; }
    public string Motivo { get; set; } = "";

    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
}
