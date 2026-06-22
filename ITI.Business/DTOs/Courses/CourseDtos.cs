using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.Courses;
public record CourseReadDto(int Id,string Name,int? Duration,int? TopicId,string? TopicName);
public class CourseCreateDto { [Required,MaxLength(50)] public string Name { get; set; }=""; [Range(1,1000)] public int? Duration { get; set; } public int? TopicId { get; set; } }
public class CourseUpdateDto : CourseCreateDto { }
