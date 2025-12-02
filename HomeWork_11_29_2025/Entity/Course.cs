namespace HomeWork_11_29_2025.Entity;

public class Course
{
    public int Id{get;set;}
    public string Title { get; set; }
    public int Credits { get; set; }
    public override string ToString()
    {
        return $"Id: {Id} | Title: {Title} | Credits: {Credits}";
    }
}