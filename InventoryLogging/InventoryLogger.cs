using System.Text.Json;

namespace InventoryLogging
{
  public class InventoryLogger<T> where T : IInventoryEntity
  {
    private readonly string _filePath;
    private readonly List<T> _items = new();

    public InventoryLogger(string filePath)
    {
      _filePath = filePath;
    }

    public void Add(T item) => _items.Add(item);

    public IEnumerable<T> GetAll() => _items;

    public void SaveToFile()
    {
      var json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(_filePath, json);
    }

    public void LoadFromFile()
    {
      if (File.Exists(_filePath))
      {
        var json = File.ReadAllText(_filePath);
        var data = JsonSerializer.Deserialize<List<T>>(json);
        if (data != null)
          _items.AddRange(data);
      }
    }
  }
}
