using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.Departments;
public record DepartmentReadDto(int Id,string Name,string? Description,string? Location,int? ManagerId,DateTime? ManagerHireDate);
public class DepartmentCreateDto { [Required,MaxLength(50)] public string Name { get; set; }=""; [MaxLength(100)] public string? Description { get; set; } [MaxLength(50)] public string? Location { get; set; } public int? ManagerId { get; set; } public DateTime? ManagerHireDate { get; set; } }
public class DepartmentUpdateDto : DepartmentCreateDto { }
