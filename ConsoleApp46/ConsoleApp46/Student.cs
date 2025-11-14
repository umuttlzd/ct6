namespace ConsoleApp46;

public class Student
{
    private static int autoId = 0;
    public int Id {  get; set; }
    public Student()
    {
        autoId++;
        Id=autoId;
    }
    public string Name { get; set; }
    public override string ToString()
    {
        return $"{Id}-{Name}";
    }
}
