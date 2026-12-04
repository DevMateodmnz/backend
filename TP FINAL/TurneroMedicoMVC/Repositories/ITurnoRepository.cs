// Autor: Javier Romano (CRUD de Turno) y Mateo Dominguez (consultas de catalogos Doctor/Paciente y validaciones)
using TurneroMedicoMVC.Models;

namespace TurneroMedicoMVC.Repositories;

public interface ITurnoRepository
{
    // --- Javier Romano: operaciones CRUD de Turno ---
    List<Turno> ObtenerTodos();
    Turno? ObtenerPorId(int id);
    void Agregar(Turno turno);
    void Actualizar(Turno turno);
    void Eliminar(Turno turno);

    // --- Mateo Dominguez: catalogos (Doctor/Paciente) y consultas para reglas de negocio ---
    List<Doctor> ObtenerDoctores();
    List<Paciente> ObtenerPacientes();
    bool ExisteDoctor(int doctorId);
    bool ExistePaciente(int pacienteId);
    bool ExisteTurnoParaDoctorEnHorario(int doctorId, DateTime horario, int? ignorarTurnoId = null);
}
