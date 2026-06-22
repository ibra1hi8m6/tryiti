namespace ITI.Data.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public int? ManagerId { get; set; }
    public DateTime? ManagerHireDate { get; set; }
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Instructor> Instructors { get; set; } = [];
}
