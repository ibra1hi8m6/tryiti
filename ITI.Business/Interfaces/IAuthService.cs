using ITI.Business.DTOs.Auth;
namespace ITI.Business.Interfaces;
public interface IAuthService { Task<AuthResultDto> Register(RegisterDto dto); Task<AuthResultDto> Login(LoginDto dto); Task SeedRoles(); }
