// Autor: Mateo Dominguez — Interfaz de la capa de servicio para operaciones y reglas de negocio de Turnos
using TurneroMedicoMVC.DTOs;
using TurneroMedicoMVC.Models;

namespace TurneroMedicoMVC.Services;

public interface ITurnoService
{
    List<TurnoListDto> ListarTurnos();
    TurnoEditDto? BuscarParaEditar(int id);
    TurnoListDto? BuscarDetalle(int id);
    List<Doctor> ListarDoctores();
    List<Paciente> ListarPacientes();
    string? CrearTurno(TurnoCreateDto dto);
    string? EditarTurno(TurnoEditDto dto);
    void EliminarTurno(int id);
}
