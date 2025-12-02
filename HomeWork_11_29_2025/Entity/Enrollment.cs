namespace HomeWork_11_29_2025.Entity;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public override string ToString()
    {
        return $"Id: {Id} | Student Id: {StudentId} | Course Id: {CourseId}  | Enrollments Date: {EnrollmentDate}";
    }
}