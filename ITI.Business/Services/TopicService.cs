using ITI.Business.DTOs.Topics;using ITI.Business.Interfaces;using ITI.Data.DbContext;using ITI.Data.Models;using ITI.Data.Repositories;using Microsoft.EntityFrameworkCore;
namespace ITI.Business.Services;
public class TopicService(ITIContext context,IGenericRepository<Topic> repository):ITopicService
{
 public Task<List<TopicReadDto>> GetAll()=>context.Topics.AsNoTracking().Select(x=>new TopicReadDto(x.Id,x.Name)).ToListAsync();public async Task<TopicReadDto?> GetById(int id){var x=await repository.GetById(id);return x is null?null:new(x.Id,x.Name);}
 public async Task<TopicReadDto> Add(TopicCreateDto d){var id=(await context.Topics.MaxAsync(x=>(int?)x.Id)??0)+1;var x=new Topic{Id=id,Name=d.Name};await repository.Add(x);await repository.Save();return new(x.Id,x.Name);}public async Task<bool> Update(int id,TopicUpdateDto d){var x=await repository.GetById(id);if(x is null)return false;x.Name=d.Name;repository.Update(x);await repository.Save();return true;}public async Task<bool> Delete(int id){var x=await repository.GetById(id);if(x is null)return false;repository.Delete(x);await repository.Save();return true;}
}
