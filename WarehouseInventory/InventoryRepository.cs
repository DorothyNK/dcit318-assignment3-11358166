namespace WarehouseInventory
{
  public class InventoryRepository
  {
    private readonly Dictionary<string, IInventoryItem> _items = new();

    public void Add(IInventoryItem item)
    {
      if (_items.ContainsKey(item.Name))
        throw new DuplicateItemException($"Item '{item.Name}' already exists.");
      _items[item.Name] = item;
    }

    public IEnumerable<IInventoryItem> GetAll() => _items.Values;

    public IInventoryItem Get(string name)
    {
      if (!_items.ContainsKey(name))
        throw new ItemNotFoundException($"Item '{name}' not found.");
      return _items[name];
    }
  }
}
