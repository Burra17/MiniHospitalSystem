using MiniHospitalSystem.Interfaces;

namespace MiniHospitalSystem.Strategies;

public class NormalPriority : IPriorityStrategy
{
    public string GetPriorityLevel() => "Normal prioritet (Väntrum)";
}