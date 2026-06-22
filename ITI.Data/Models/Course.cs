namespace ITI.Data.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Duration { get; set; }
    public int? TopicId { get; set; }
    public Topic? Topic { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; } = [];
    public ICollection<InstructorCourse> InstructorCourses { get; set; } = [];
}
