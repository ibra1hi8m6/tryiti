using System.Security.Claims;using ITI.Business.DTOs.InstructorCourses;using ITI.Business.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace ITI.Api.Controllers;
[ApiController,Route("api/instructors"),Authorize(Roles="Admin,Instructor")]
public class InstructorCoursesController(IInstructorCourseService service):ControllerBase
{
 private bool Allowed(int id)=>User.IsInRole("Admin")||int.TryParse(User.FindFirstValue("instructorId"),out var own)&&own==id;
 [HttpGet("{id:int}/courses")]public async Task<IActionResult> Get(int id)=>Allowed(id)?Ok(await service.GetInstructorCourses(id)):Forbid();
 [Authorize(Roles="Admin"),HttpPost("{id:int}/courses/{courseId:int}")]public async Task<IActionResult> Add(int id,int courseId,InstructorCourseCreateDto dto)=>await service.AddInstructorCourse(id,courseId,dto) is{} x?Ok(x):BadRequest(new{message="Invalid or duplicate relation."});
 [Authorize(Roles="Admin"),HttpPut("{id:int}/courses/{courseId:int}/evaluation")]public async Task<IActionResult> Update(int id,int courseId,InstructorCourseUpdateDto dto)=>await service.UpdateEvaluation(id,courseId,dto)?NoContent():NotFound();
 [Authorize(Roles="Admin"),HttpDelete("{id:int}/courses/{courseId:int}")]public async Task<IActionResult> Delete(int id,int courseId)=>await service.DeleteInstructorCourse(id,courseId)?NoContent():NotFound();
}
