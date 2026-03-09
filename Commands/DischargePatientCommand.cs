using MiniHospitalSystem.Interfaces;
using MiniHospitalSystem.Models;

namespace MiniHospitalSystem.Commands;

public class DischargePatientCommand : ICommand
{
    private Patient _patient;

    public DischargePatientCommand(Patient patient)
    {
        _patient = patient;
    }

    public void Execute()
    {
        _patient.Status = PatientStatus.Discharged;
    }
}