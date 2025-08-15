namespace WarehouseInventory
{
  public class GroceryItem : IInventoryItem
  {
    public string Name { get; }
    public int Quantity { get; }

    public GroceryItem(string name, int qty)
    {
      Name = name;
      Quantity = qty;
    }
  }
}
