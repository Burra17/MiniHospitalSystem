using MiniHospitalSystem.Interfaces;
using MiniHospitalSystem.Models;

namespace MiniHospitalSystem.Observers;

public class DoctorNotifier : IObserver
{
    public void Update(Patient patient)
    {
        // Läkarsökaren plingar BARA om patienten har blivit behandlad
        if (patient.Status == PatientStatus.Treated)
        {
            Console.WriteLine($"[Läkarsökare] Behandling klar för {patient.Name}. Redo för utvärdering.");
        }
    }
}