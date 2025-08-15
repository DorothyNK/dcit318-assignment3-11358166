namespace SchoolGrading
{
  public class StudentResultProcessor
  {
    public string GetGrade(Student student)
    {
      if (student.Score < 0 || student.Score > 100)
        throw new InvalidScoreFormatException($"Invalid score {student.Score} for {student.Name}");

      if (student.Score >= 80) return "A";
      if (student.Score >= 70) return "B";
      if (student.Score >= 60) return "C";
      if (student.Score >= 50) return "D";
      return "F";
    }
  }
}
