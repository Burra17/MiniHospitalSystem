using MiniHospitalSystem.Interfaces;
using MiniHospitalSystem.Models;

namespace MiniHospitalSystem.Observers;

public class WardDisplay : IObserver
{
    public void Update(Patient patient)
    {
        Console.WriteLine($"[Avdelningsskärm] PATIENTUPPDATERING: {patient.Name} har nu status: {patient.Status}");
    }
}