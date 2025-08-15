namespace SchoolGrading
{
  public class GradingApp
  {
    public void Run()
    {
      var students = new List<Student>
            {
                new Student("Alice", 85),
                new Student("Bob", 72),
                new Student("Charlie", 65),
                new Student("Daisy", 45)
            };

      var processor = new StudentResultProcessor();
      foreach (var s in students)
      {
        try
        {
          var grade = processor.GetGrade(s);
          Console.WriteLine($"{s.Name}: {grade}");
        }
        catch (Exception ex)
        {
          Console.WriteLine($"Error for {s.Name}: {ex.Message}");
        }
      }
    }
  }
}
