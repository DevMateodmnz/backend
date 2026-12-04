// Autor: Javier Romano — DTOs de Turno (TurnoCreateDto, TurnoEditDto, TurnoListDto)
namespace TurneroMedicoMVC.DTOs;

public class TurnoCreateDto
{
    public DateTime Horario { get; set; }
    public string Motivo { get; set; } = "";
    public int DoctorId { get; set; }
    public int PacienteId { get; set; }
}

public class TurnoEditDto
{
    public int Id { get; set; }
    public DateTime Horario { get; set; }
    public string Motivo { get; set; } = "";
    public int DoctorId { get; set; }
    public int PacienteId { get; set; }
}

public class TurnoListDto
{
    public int Id { get; set; }
    public DateTime Horario { get; set; }
    public string Motivo { get; set; } = "";
    public string NombreDoctor { get; set; } = "";
    public string NombrePaciente { get; set; } = "";
}
