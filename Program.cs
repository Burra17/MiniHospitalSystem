using MiniHospitalSystem.Facades;
using MiniHospitalSystem.Strategies;
using MiniHospitalSystem.Models;

namespace MiniHospitalSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till Mini Hospital System \n");

            // 1. Skapa vår fasad (som hanterar all komplex logik bakom kulisserna)
            HospitalFacade hospital = new HospitalFacade();

            // 2. Skriv in patienter med olika prioriteringar (Strategy Pattern)
            Patient p1 = hospital.AdmitPatient("Kalle Anka", new NormalPriority());
            Patient p2 = hospital.AdmitPatient("Joakim von Anka", new PremiumPriority());
            Patient p3 = hospital.AdmitPatient("Knatte", new AcutePriority());

            // 3. Utför behandlingar (Command Pattern) 
            // - Statusändringen triggar utskrifter (Observer Pattern) 
            // - Och allt sparas i historiken (Singleton Pattern)
            hospital.TreatPatient(p3);
            hospital.TreatPatient(p2);

            // 4. Skriv ut en patient
            hospital.DischargePatient(p2);

            Console.WriteLine("\nTryck på valfri tangent för att stänga...");
            Console.ReadLine();
        }
    }
}