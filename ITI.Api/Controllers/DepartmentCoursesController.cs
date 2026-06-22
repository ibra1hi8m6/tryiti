using ITI.Business.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace ITI.Api.Controllers;
[ApiController,Route("api/departments"),Authorize(Roles="Admin")]
public class DepartmentCoursesController(IDepartmentCourseService service):ControllerBase{[HttpGet("{id:int}/courses")]public async Task<IActionResult> Get(int id)=>Ok(await service.GetDepartmentCourses(id));}
