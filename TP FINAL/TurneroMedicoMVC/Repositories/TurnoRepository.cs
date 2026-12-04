// Autor: Javier Romano (CRUD de Turno con EF Core) y Mateo Dominguez (consultas de catalogos y reglas de negocio)
using Microsoft.EntityFrameworkCore;
using TurneroMedicoMVC.Data;
using TurneroMedicoMVC.Models;

namespace TurneroMedicoMVC.Repositories;

public class TurnoRepository : ITurnoRepository
{
    private readonly TurneroDbContext _context;

    public TurnoRepository(TurneroDbContext context)
    {
        _context = context;
    }

    // --- Javier Romano: CRUD de Turnos ---

    public List<Turno> ObtenerTodos()
    {
        return _context.Turnos
            .Include(t => t.Doctor)
            .Include(t => t.Paciente)
            .OrderBy(t => t.Horario)
            .ToList();
    }

    public Turno? ObtenerPorId(int id)
    {
        return _context.Turnos
            .Include(t => t.Doctor)
            .Include(t => t.Paciente)
            .FirstOrDefault(t => t.Id == id);
    }

    public void Agregar(Turno turno)
    {
        _context.Turnos.Add(turno);
        _context.SaveChanges();
    }

    public void Actualizar(Turno turno)
    {
        _context.Turnos.Update(turno);
        _context.SaveChanges();
    }

    public void Eliminar(Turno turno)
    {
        _context.Turnos.Remove(turno);
        _context.SaveChanges();
    }

    // --- Mateo Dominguez: catalogos (Doctor/Paciente) y verificaciones ---

    public List<Doctor> ObtenerDoctores()
    {
        return _context.Doctores.ToList();
    }

    public List<Paciente> ObtenerPacientes()
    {
        return _context.Pacientes.ToList();
    }

    public bool ExisteDoctor(int doctorId)
    {
        Doctor? doctor = _context.Doctores.FirstOrDefault(d => d.Id == doctorId);
        return doctor != null;
    }

    public bool ExistePaciente(int pacienteId)
    {
        Paciente? paciente = _context.Pacientes.FirstOrDefault(p => p.Id == pacienteId);
        return paciente != null;
    }

    public bool ExisteTurnoParaDoctorEnHorario(int doctorId, DateTime horario, int? ignorarTurnoId = null)
    {
        List<Turno> turnosEnHorario = _context.Turnos
            .Where(t => t.DoctorId == doctorId && t.Horario == horario)
            .ToList();

        foreach (Turno t in turnosEnHorario)
        {
            if (ignorarTurnoId == null || t.Id != ignorarTurnoId.Value)
            {
                return true;
            }
        }

        return false;
    }
}
