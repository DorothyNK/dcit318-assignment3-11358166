namespace InventoryLogging
{
  public class InventoryApp
  {
    private readonly InventoryLogger<InventoryItem> _logger;

    public InventoryApp(string filePath)
    {
      _logger = new InventoryLogger<InventoryItem>(filePath);
    }

    public void SeedSampleData()
    {
      _logger.Add(new InventoryItem("Table", 5));
      _logger.Add(new InventoryItem("Chair", 10));
      _logger.Add(new InventoryItem("Fan", 3));
    }

    public void SaveData() => _logger.SaveToFile();
  }
}
