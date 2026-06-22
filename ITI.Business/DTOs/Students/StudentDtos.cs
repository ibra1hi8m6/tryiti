using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.Students;
public record StudentReadDto(int Id,string? FirstName,string? LastName,string FullName,string? Address,int? Age,int? DepartmentId,string? DepartmentName,int? SupervisorId);
public class StudentCreateDto { [Required,MaxLength(50)] public string FirstName { get; set; }=""; [MaxLength(50)] public string? LastName { get; set; } [MaxLength(100)] public string? Address { get; set; } [Range(15,100)] public int? Age { get; set; } public int? DepartmentId { get; set; } public int? SupervisorId { get; set; } }
public class StudentUpdateDto : StudentCreateDto { }
