namespace HealthcareSystem
{
  public class HealthSystemApp
  {
    private readonly List<Patient> _patients = new();
    private readonly List<Prescription> _prescriptions = new();

    public void Run()
    {
      _patients.Add(new Patient(1, "John Doe", 30));
      _patients.Add(new Patient(2, "Jane Smith", 25));

      _prescriptions.Add(new Prescription(1, "Amoxicillin", 10));
      _prescriptions.Add(new Prescription(2, "Ibuprofen", 20));

      Console.WriteLine("[HealthSystemApp] Patients:");
      foreach (var p in _patients)
        Console.WriteLine($"  - {p.Name}, Age {p.Age}");

      Console.WriteLine("[HealthSystemApp] Prescriptions:");
      foreach (var pr in _prescriptions)
        Console.WriteLine($"  - {pr.DrugName}, Qty {pr.Quantity}");
    }
  }
}
