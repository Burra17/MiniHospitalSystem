using MiniHospitalSystem.Interfaces;

namespace MiniHospitalSystem.Strategies;

public class AcutePriority : IPriorityStrategy
{
    public string GetPriorityLevel() => "AKUT (Direkt till läkare!)";
}