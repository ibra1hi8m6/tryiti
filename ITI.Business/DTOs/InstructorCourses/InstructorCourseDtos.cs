using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.InstructorCourses;
public record InstructorCourseReadDto(int InstructorId,string? InstructorName,int CourseId,string CourseName,string? Evaluation);
public class InstructorCourseCreateDto { [MaxLength(50)] public string? Evaluation { get; set; } }
public class InstructorCourseUpdateDto : InstructorCourseCreateDto { }
