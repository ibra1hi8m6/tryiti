using ITI.Business.DTOs.Topics;using ITI.Business.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace ITI.Api.Controllers;
[ApiController,Route("api/topics"),Authorize(Roles="Admin")]
public class TopicsController(ITopicService service):ControllerBase
{[HttpGet]public async Task<IActionResult> GetAll()=>Ok(await service.GetAll());[HttpGet("{id:int}")]public async Task<IActionResult> GetById(int id)=>await service.GetById(id) is{} x?Ok(x):NotFound();[HttpPost]public async Task<IActionResult> Add(TopicCreateDto dto){var x=await service.Add(dto);return CreatedAtAction(nameof(GetById),new{id=x.Id},x);}[HttpPut("{id:int}")]public async Task<IActionResult> Update(int id,TopicUpdateDto dto)=>await service.Update(id,dto)?NoContent():NotFound();[HttpDelete("{id:int}")]public async Task<IActionResult> Delete(int id)=>await service.Delete(id)?NoContent():NotFound();}
