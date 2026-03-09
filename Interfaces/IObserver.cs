using MiniHospitalSystem.Models;

namespace MiniHospitalSystem.Interfaces;

public interface IObserver
{
    void Update(Patient patient);
}