// Autor: Mateo Dominguez — Mapper manual para convertir entre la entidad Turno y los DTOs
using TurneroMedicoMVC.DTOs;
using TurneroMedicoMVC.Models;

namespace TurneroMedicoMVC.Mappers;

public class TurnoMapper
{
    public Turno ToEntity(TurnoCreateDto dto)
    {
        Turno turno = new Turno();
        turno.Horario = dto.Horario;
        turno.Motivo = dto.Motivo.Trim();
        turno.DoctorId = dto.DoctorId;
        turno.PacienteId = dto.PacienteId;
        return turno;
    }

    public TurnoEditDto ToEditDto(Turno turno)
    {
        TurnoEditDto dto = new TurnoEditDto();
        dto.Id = turno.Id;
        dto.Horario = turno.Horario;
        dto.Motivo = turno.Motivo;
        dto.DoctorId = turno.DoctorId;
        dto.PacienteId = turno.PacienteId;
        return dto;
    }

    public TurnoListDto ToListDto(Turno turno)
    {
        TurnoListDto dto = new TurnoListDto();
        dto.Id = turno.Id;
        dto.Horario = turno.Horario;
        dto.Motivo = turno.Motivo;
        dto.NombreDoctor = turno.Doctor != null ? turno.Doctor.Nombre : "";
        dto.NombrePaciente = turno.Paciente != null ? turno.Paciente.Nombre : "";
        return dto;
    }
}
