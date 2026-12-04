// Autor: Mateo Dominguez — Servicio de Turnos (reglas de negocio y coordinacion entre TurnoMapper e ITurnoRepository)
using TurneroMedicoMVC.DTOs;
using TurneroMedicoMVC.Mappers;
using TurneroMedicoMVC.Models;
using TurneroMedicoMVC.Repositories;

namespace TurneroMedicoMVC.Services;

public class TurnoService : ITurnoService
{
    private readonly ITurnoRepository _repo;
    private readonly TurnoMapper _mapper;

    public TurnoService(ITurnoRepository repo, TurnoMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public List<TurnoListDto> ListarTurnos()
    {
        List<Turno> turnos = _repo.ObtenerTodos();
        List<TurnoListDto> lista = new List<TurnoListDto>();

        foreach (Turno t in turnos)
        {
            lista.Add(_mapper.ToListDto(t));
        }

        return lista;
    }

    public TurnoEditDto? BuscarParaEditar(int id)
    {
        Turno? turno = _repo.ObtenerPorId(id);
        if (turno == null) return null;

        return _mapper.ToEditDto(turno);
    }

    public TurnoListDto? BuscarDetalle(int id)
    {
        Turno? turno = _repo.ObtenerPorId(id);
        if (turno == null) return null;

        return _mapper.ToListDto(turno);
    }

    public List<Doctor> ListarDoctores()
    {
        return _repo.ObtenerDoctores();
    }

    public List<Paciente> ListarPacientes()
    {
        return _repo.ObtenerPacientes();
    }

    public string? CrearTurno(TurnoCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Motivo))
        {
            return "El motivo es obligatorio.";
        }

        if (dto.Horario < DateTime.Now)
        {
            return "El horario del turno no puede estar en el pasado.";
        }

        if (!_repo.ExisteDoctor(dto.DoctorId))
        {
            return "El doctor seleccionado no existe.";
        }

        if (!_repo.ExistePaciente(dto.PacienteId))
        {
            return "El paciente seleccionado no existe.";
        }

        if (_repo.ExisteTurnoParaDoctorEnHorario(dto.DoctorId, dto.Horario))
        {
            return "Ese doctor ya tiene un turno asignado en ese horario.";
        }

        Turno turno = _mapper.ToEntity(dto);
        _repo.Agregar(turno);
        return null;
    }

    public string? EditarTurno(TurnoEditDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Motivo))
        {
            return "El motivo es obligatorio.";
        }

        if (dto.Horario < DateTime.Now)
        {
            return "El horario del turno no puede estar en el pasado.";
        }

        Turno? turno = _repo.ObtenerPorId(dto.Id);
        if (turno == null)
        {
            return "No se encontro el turno.";
        }

        if (!_repo.ExisteDoctor(dto.DoctorId))
        {
            return "El doctor seleccionado no existe.";
        }

        if (!_repo.ExistePaciente(dto.PacienteId))
        {
            return "El paciente seleccionado no existe.";
        }

        if (_repo.ExisteTurnoParaDoctorEnHorario(dto.DoctorId, dto.Horario, dto.Id))
        {
            return "Ese doctor ya tiene otro turno asignado en ese horario.";
        }

        turno.Horario = dto.Horario;
        turno.Motivo = dto.Motivo.Trim();
        turno.DoctorId = dto.DoctorId;
        turno.PacienteId = dto.PacienteId;

        _repo.Actualizar(turno);
        return null;
    }

    public void EliminarTurno(int id)
    {
        Turno? turno = _repo.ObtenerPorId(id);
        if (turno != null)
        {
            _repo.Eliminar(turno);
        }
    }
}
