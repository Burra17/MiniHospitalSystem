using MiniHospitalSystem.Interfaces;
using MiniHospitalSystem.Models;

namespace MiniHospitalSystem.Commands;

public class TreatPatientCommand : ICommand
{
    private Patient _patient;

    public TreatPatientCommand(Patient patient)
    {
        _patient = patient;
    }

    public void Execute()
    {
        _patient.Status = PatientStatus.Treated; // Detta kommer att trigga Observer och Logger!
    }
}