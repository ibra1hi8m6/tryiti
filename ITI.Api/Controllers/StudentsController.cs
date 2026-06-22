using ITI.Business.DTOs.Students;using ITI.Business.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace ITI.Api.Controllers;
[ApiController,Route("api/students"),Authorize(Roles="Admin,Instructor")]
public class StudentsController(IStudentService service):ControllerBase
{
 [HttpGet]public async Task<IActionResult> GetAll()=>Ok(await service.GetAll());[HttpGet("{id:int}")]public async Task<IActionResult> GetById(int id)=>await service.GetById(id) is{} x?Ok(x):NotFound();
 [Authorize(Roles="Admin"),HttpPost]public async Task<IActionResult> Add(StudentCreateDto dto){var x=await service.Add(dto);return CreatedAtAction(nameof(GetById),new{id=x.Id},x);}
 [Authorize(Roles="Admin"),HttpPut("{id:int}")]public async Task<IActionResult> Update(int id,StudentUpdateDto dto)=>await service.Update(id,dto)?NoContent():NotFound();[Authorize(Roles="Admin"),HttpDelete("{id:int}")]public async Task<IActionResult> Delete(int id)=>await service.Delete(id)?NoContent():NotFound();
}
