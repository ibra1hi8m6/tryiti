using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.Instructors;
public record InstructorReadDto(int Id,string? Name,string? Degree,decimal? Salary,int? DepartmentId,string? DepartmentName);
public class InstructorCreateDto { [Required,MaxLength(50)] public string Name { get; set; }=""; [MaxLength(50)] public string? Degree { get; set; } [Range(0,double.MaxValue)] public decimal? Salary { get; set; } public int? DepartmentId { get; set; } }
public class InstructorUpdateDto : InstructorCreateDto { }
