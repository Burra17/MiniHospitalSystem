using MiniHospitalSystem.Interfaces;
using MiniHospitalSystem.Core;

namespace MiniHospitalSystem.Models;

public class Patient
{
    private List<IObserver> _observers = new List<IObserver>();
    private PatientStatus _status;

    public string Name { get; private set; }
    public IPriorityStrategy Priority { get; private set; }

    public PatientStatus Status
    {
        get { return _status; }
        set
        {
            _status = value;
            // Singleton i action: Vi loggar statusbytet direkt
            HospitalLogger.Instance.Log($"Patient {Name} bytte status till {_status}.");
            Notify(); // Observer i action: Säg till alla som lyssnar!
        }
    }

    public Patient(string name, IPriorityStrategy priority)
    {
        Name = name;
        Priority = priority;
        _status = PatientStatus.Registered;

        HospitalLogger.Instance.Log($"Ny patient inskriven: {Name} [{Priority.GetPriorityLevel()}]");
    }

    public void Attach(IObserver observer) => _observers.Add(observer);
    public void Detach(IObserver observer) => _observers.Remove(observer);

    private void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(this);
        }
    }
}