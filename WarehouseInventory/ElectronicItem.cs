namespace WarehouseInventory
{
  public class ElectronicItem : IInventoryItem
  {
    public string Name { get; }
    public int Quantity { get; }

    public ElectronicItem(string name, int qty)
    {
      Name = name;
      Quantity = qty;
    }
  }
}
