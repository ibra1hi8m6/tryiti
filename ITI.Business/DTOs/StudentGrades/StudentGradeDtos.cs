using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.StudentGrades;
public record StudentGradeReadDto(int StudentId,string StudentName,int CourseId,string CourseName,int? Grade);
public class StudentGradeCreateDto { [Range(0,100)] public int? Grade { get; set; } }
public class StudentGradeUpdateDto : StudentGradeCreateDto { }
