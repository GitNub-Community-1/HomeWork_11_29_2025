using HomeWork_11_29_2025;
using HomeWork_11_29_2025.Entity;

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
    new Student { Id = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
    new Student { Id = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
};


List<Course> courses = new List<Course>
{
    new Course { Id = 101, Title = "Mathematics", Credits = 4 },
    new Course { Id = 102, Title = "Computer Science", Credits = 3 },
    new Course { Id = 103, Title = "Physics", Credits = 4 }
};


List<Enrollment> enrollments = new List<Enrollment>
{
    new Enrollment { Id = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
    new Enrollment { Id = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
    new Enrollment { Id = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
    new Enrollment { Id = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
    new Enrollment { Id = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
    new Enrollment { Id = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
};
Console.WriteLine("Task 1");
var mathStudents = enrollments
    .Where(e => courses.Any(c => c.Id == e.CourseId && c.Title == "Mathematics"))
    .Select(e => students.First(s => s.Id == e.StudentId));
mathStudents.Dump();

Console.WriteLine("Task 2");
var charlieSt = students.Where(s => s.Name == "Charlie").First();
var charlieCourseIds = enrollments.Where(e => e.StudentId == charlieSt.Id)
    .Select(e => e.CourseId);
var charlieCourse = courses.Where(c => charlieCourseIds.Contains(c.Id));
charlieCourse.Dump();

var multiStudents = students
    .Where(s => enrollments.Count(e => e.StudentId == s.Id) > 1)
    .Select(s => s.Name);
multiStudents.Dump();


Console.WriteLine("Task 3");
var result4 = enrollments
    .Select(e => new
    {
        student = students.First(s => s.Id == e.StudentId),
        course = courses.First(c => c.Id == e.CourseId)
    })
    .GroupBy(x => x.course.Title)
    .Select(g => new
    {
        Course = g.Key,
        AvgAge = g.Average(x => DateTime.Today.Year - x.student.DateOfBirth.Year)
    });
result4.Dump();


Console.WriteLine("Task 4");
var result5 = enrollments
    .Where(e => e.EnrollmentDate.Year == 2023)
    .Select(e => new
    {
        studentName = students.First(s => s.Id == e.StudentId).Name,
        courseTitle = courses.First(c => c.Id == e.CourseId).Title,
        credits = courses.First(c => c.Id == e.CourseId).Credits
    })
    .Where(x => x.credits >= 4);
result5.Dump();


Console.WriteLine("Task 5");
var result6 = students
    .Select(s => new {
        Name = s.Name,
        TotalCredits = enrollments
            .Where(e => e.StudentId == s.Id)
            .Sum(e => courses.First(c => c.Id == e.CourseId).Credits)
    });
result6.Dump();


Console.WriteLine("Task 6");
var result7 = courses
    .Select(c => new {
        Course = c.Title,
        Count = enrollments.Count(e => e.CourseId == c.Id)
    });
result7.Dump();



Console.WriteLine("Task 7");
var bob = students.First(s => s.Name == "Bob");
var bobCourses = enrollments
    .Where(e => e.StudentId == bob.Id)
    .Select(e => e.CourseId);


Console.WriteLine("Task 8");
var notEnrolled = courses
    .Where(c => !bobCourses.Contains(c.Id))
    .Select(c => c.Title);

notEnrolled.Dump();