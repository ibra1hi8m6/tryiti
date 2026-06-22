namespace ITI.Data.Models;

public class InstructorCourse
{
    public int InstructorId { get; set; }
    public int CourseId { get; set; }
    public string? Evaluation { get; set; }
    public Instructor Instructor { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
