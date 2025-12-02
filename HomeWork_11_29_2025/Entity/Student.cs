namespace HomeWork_11_29_2025.Entity;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    public override string ToString()
    {
        return $"Id: {Id} | Name: {Name} | Date of birth: {DateOfBirth:dd.MM.yyyy}";
    }
}