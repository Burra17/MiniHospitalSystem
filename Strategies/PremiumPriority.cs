using MiniHospitalSystem.Interfaces;

namespace MiniHospitalSystem.Strategies;

public class PremiumPriority : IPriorityStrategy
{
    public string GetPriorityLevel() => "Premium (VIP-rum med kaffe)";
}