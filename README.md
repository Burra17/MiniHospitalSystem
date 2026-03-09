# MiniHospitalSystem

En övning i att kombinera flera designmönster i ett sammanhängande system. Systemet simulerar ett förenklat sjukhus där patienter tas emot, behandlas och skrivs ut — och varje steg demonstrerar hur olika mönster samverkar.

## Designmönster som används

| Mönster | Syfte i systemet |
|---------|-----------------|
| **Strategy** | Bestämmer patientens prioritetsnivå (Normal / Akut / Premium) vid inskrivning |
| **Command** | Kapslar in åtgärder (`TreatPatientCommand`, `DischargePatientCommand`) som objekt |
| **Observer** | Notifierar avdelningsskärm och läkarsökare automatiskt vid statusändringar |
| **Singleton** | En enda, trådsäker `HospitalLogger`-instans för centraliserad loggning |
| **Facade** | `HospitalFacade` ger ett enkelt gränssnitt som döljer all underliggande komplexitet |

## Projektstruktur

```
MiniHospitalSystem/
├── Commands/           # Command-mönstret
│   ├── TreatPatientCommand.cs
│   └── DischargePatientCommand.cs
├── Core/               # Singleton-logger
│   └── HospitalLogger.cs
├── Facades/            # Facade-mönstret
│   └── HospitalFacade.cs
├── Interfaces/         # Kontrakt
│   ├── ICommand.cs
│   ├── IObserver.cs
│   └── IPriorityStrategy.cs
├── Models/             # Domänmodeller
│   ├── Patient.cs
│   └── PatientStatus.cs
├── Observers/          # Observer-mönstret
│   ├── DoctorNotifier.cs
│   └── WardDisplay.cs
├── Strategies/         # Strategy-mönstret
│   ├── NormalPriority.cs
│   ├── AcutePriority.cs
│   └── PremiumPriority.cs
└── Program.cs
```

## Hur mönstren samverkar

```
Program.cs
  └─ HospitalFacade (Facade)
       ├─ Skapar Patient med vald IPriorityStrategy (Strategy)
       ├─ Kopplar på WardDisplay + DoctorNotifier (Observer)
       └─ Kör TreatPatientCommand / DischargePatientCommand (Command)
            └─ Patient.Status ändras
                 ├─ HospitalLogger.Instance.Log() (Singleton)
                 └─ Notify() → alla observers meddelas
```

**Exempel — behandla en patient:**

1. Facade skapar `TreatPatientCommand` och kör `Execute()`
2. Kommandot sätter `patient.Status = Treated`
3. Statussettern loggar händelsen via `HospitalLogger` (Singleton)
4. Statussettern anropar `Notify()` som itererar alla observers
5. `WardDisplay` visar uppdateringen på avdelningsskärmen
6. `DoctorNotifier` skickar signal till läkarsökaren

## Köra projektet

```bash
dotnet run
```

## Lärandemål

- Förstå hur flera mönster kan samexistera och komplettera varandra
- Strategy ger flexibilitet vid objektskapande
- Command frikopplar anropare från utförare
- Observer möjliggör reaktiva uppdateringar utan hård koppling
- Singleton säkerställer en gemensam resurs
- Facade förenklar användningen av hela systemet utifrån
