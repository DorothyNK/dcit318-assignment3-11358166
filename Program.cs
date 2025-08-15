using FinanceManagement;
using HealthcareSystem;
using WarehouseInventory;
using SchoolGrading;
using InventoryLogging;

class Program
{
  static void Main()
  {
    Console.WriteLine("=== FINANCE MANAGEMENT APP ===");
    new FinanceApp().Run();

    Console.WriteLine("\n=== HEALTHCARE SYSTEM ===");
    new HealthSystemApp().Run();

    Console.WriteLine("\n=== WAREHOUSE INVENTORY ===");
    new WareHouseManager().Run();

    Console.WriteLine("\n=== SCHOOL GRADING SYSTEM ===");
    new GradingApp().Run();

    Console.WriteLine("\n=== INVENTORY LOGGING ===");
    var invApp = new InventoryApp("inventory.json");
    invApp.SeedSampleData();
    invApp.SaveData();


    var invReload = new InventoryLogger<InventoryItem>("inventory.json");
    invReload.LoadFromFile();
    Console.WriteLine("[InventoryApp] Items after reload:");
    foreach (var item in invReload.GetAll())
      Console.WriteLine($"  - {item}");

    Console.WriteLine("\n=== Done ===");
  }
}
