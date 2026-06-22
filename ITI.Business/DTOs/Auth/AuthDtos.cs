using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.Auth;
public class RegisterDto { [Required] public string FullName { get; set; }=""; [Required,EmailAddress] public string Email { get; set; }=""; [Required,MinLength(6)] public string Password { get; set; }=""; [Required] public string Role { get; set; }=""; public int? StudentId { get; set; } public int? InstructorId { get; set; } }
public class LoginDto { [Required,EmailAddress] public string Email { get; set; }=""; [Required] public string Password { get; set; }=""; }
public record AuthResponseDto(string Token,string UserId,string FullName,string Email,string Role,int? StudentId,int? InstructorId,DateTime ExpiresAt);
public record AuthResultDto(bool Success,string? Error,AuthResponseDto? Response) { public static AuthResultDto Fail(string error)=>new(false,error,null); public static AuthResultDto Ok(AuthResponseDto response)=>new(true,null,response); }
