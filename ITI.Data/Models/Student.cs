namespace ITI.Data.Models;

public class Student
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Address { get; set; }
    public int? Age { get; set; }
    public int? DepartmentId { get; set; }
    public int? SupervisorId { get; set; }
    public Department? Department { get; set; }
    public Student? Supervisor { get; set; }
    public ICollection<Student> SupervisedStudents { get; set; } = [];
    public ICollection<StudentCourse> StudentCourses { get; set; } = [];
}
