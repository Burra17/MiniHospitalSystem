namespace MiniHospitalSystem.Interfaces;

public interface IPriorityStrategy
{
    // En enkel metod som returnerar vilken prioritetsnivå patienten får
    string GetPriorityLevel();
}