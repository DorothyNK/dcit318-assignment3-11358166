namespace WarehouseInventory
{
  public class WareHouseManager
  {
    public void Run()
    {
      var repo = new InventoryRepository();

      try
      {
        repo.Add(new ElectronicItem("Laptop", 10));
        repo.Add(new GroceryItem("Apples", 50));

        Console.WriteLine("[WareHouseManager] Current Inventory:");
        foreach (var item in repo.GetAll())
          Console.WriteLine($"  - {item.Name}: {item.Quantity}");

        var fetched = repo.Get("Laptop");
        Console.WriteLine($"[WareHouseManager] Retrieved: {fetched.Name}, Qty: {fetched.Quantity}");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"[Error] {ex.Message}");
      }
    }
  }
}
