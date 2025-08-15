namespace InventoryLogging
{
  public class InventoryItem : IInventoryEntity
  {
    public string Name { get; }
    public int Quantity { get; }

    public InventoryItem(string name, int qty)
    {
      Name = name;
      Quantity = qty;
    }

    public override string ToString() => $"{Name} - {Quantity}";
  }
}
