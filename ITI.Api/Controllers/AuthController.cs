using ITI.Business.DTOs.Auth;using ITI.Business.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace ITI.Api.Controllers;
[ApiController,Route("api/auth")]
public class AuthController(IAuthService service):ControllerBase
{
 [AllowAnonymous,HttpPost("register")]public async Task<IActionResult> Register(RegisterDto dto){var result=await service.Register(dto);return result.Success?Ok(result.Response):BadRequest(new{message=result.Error});}
 [AllowAnonymous,HttpPost("login")]public async Task<IActionResult> Login(LoginDto dto){var result=await service.Login(dto);return result.Success?Ok(result.Response):Unauthorized(new{message=result.Error});}
}
