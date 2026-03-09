using MiniHospitalSystem.Interfaces;
using MiniHospitalSystem.Models;
using MiniHospitalSystem.Observers;
using MiniHospitalSystem.Commands;

namespace MiniHospitalSystem.Facades;

public class HospitalFacade
{
    private WardDisplay _wardDisplay;
    private DoctorNotifier _doctorNotifier;

    public HospitalFacade()
    {
        _wardDisplay = new WardDisplay();
        _doctorNotifier = new DoctorNotifier();
    }

    public Patient AdmitPatient(string name, IPriorityStrategy priority)
    {
        Console.WriteLine($"\n--- Skriver in {name} ---");
        Patient newPatient = new Patient(name, priority);

        // Fasad-magi: Vi kopplar in lyssnarna automatiskt så slipper Program.cs göra det
        newPatient.Attach(_wardDisplay);
        newPatient.Attach(_doctorNotifier);

        return newPatient;
    }

    public void TreatPatient(Patient patient)
    {
        Console.WriteLine($"\n--- Påbörjar behandling av {patient.Name} ---");
        ICommand treatCommand = new TreatPatientCommand(patient);
        treatCommand.Execute();
    }

    public void DischargePatient(Patient patient)
    {
        Console.WriteLine($"\n--- Skriver ut {patient.Name} ---");
        ICommand dischargeCommand = new DischargePatientCommand(patient);
        dischargeCommand.Execute();
    }
}