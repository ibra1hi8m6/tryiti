using System.Security.Claims;using ITI.Business.DTOs.StudentGrades;using ITI.Business.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace ITI.Api.Controllers;
[ApiController,Route("api/students"),Authorize]
public class StudentGradesController(IStudentGradeService service):ControllerBase
{
 private int? Claim(string name)=>int.TryParse(User.FindFirstValue(name),out var id)?id:null;private bool StudentAllowed(int id)=>!User.IsInRole("Student")||Claim("studentId")==id;private int? InstructorFilter()=>User.IsInRole("Instructor")?Claim("instructorId"):null;
 [HttpGet("{studentId:int}/grades")]public async Task<IActionResult> Get(int studentId)=>StudentAllowed(studentId)?Ok(await service.GetStudentGrades(studentId,InstructorFilter())):Forbid();
 [Authorize(Roles="Admin,Instructor"),HttpPost("{studentId:int}/courses/{courseId:int}/grade")]public async Task<IActionResult> Add(int studentId,int courseId,StudentGradeCreateDto dto)=>await service.AddGrade(studentId,courseId,dto,InstructorFilter()) is{} x?Ok(x):BadRequest(new{message="Invalid relation, duplicate course, or course is not taught by this instructor."});
 [Authorize(Roles="Admin,Instructor"),HttpPut("{studentId:int}/courses/{courseId:int}/grade")]public async Task<IActionResult> Update(int studentId,int courseId,StudentGradeUpdateDto dto)=>await service.UpdateGrade(studentId,courseId,dto,InstructorFilter())?NoContent():NotFound();
 [Authorize(Roles="Admin,Instructor"),HttpDelete("{studentId:int}/courses/{courseId:int}")]public async Task<IActionResult> Delete(int studentId,int courseId)=>await service.DeleteStudentCourse(studentId,courseId,InstructorFilter())?NoContent():NotFound();
}
