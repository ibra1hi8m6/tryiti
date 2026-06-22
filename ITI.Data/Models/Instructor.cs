namespace ITI.Data.Models;

public class Instructor
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Degree { get; set; }
    public decimal? Salary { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public ICollection<InstructorCourse> InstructorCourses { get; set; } = [];
}
