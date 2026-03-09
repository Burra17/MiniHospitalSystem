namespace MiniHospitalSystem.Core;

public class HospitalLogger
{
    private static HospitalLogger _instance;
    private static readonly object _lock = new object();

    // Privat konstruktor så att ingen kan skapa en "ny" logg
    private HospitalLogger() { }

    public static HospitalLogger Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new HospitalLogger();
                }
                return _instance;
            }
        }
    }

    // Metoden som alla andra klasser kommer använda för att skriva i loggen
    public void Log(string message)
    {
        Console.WriteLine($"[SJUKHUSLOGG {DateTime.Now:HH:mm:ss}] {message}");
    }
}