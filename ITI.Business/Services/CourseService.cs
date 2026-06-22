using ITI.Business.DTOs.Courses;using ITI.Business.Interfaces;using ITI.Data.DbContext;using ITI.Data.Models;using ITI.Data.Repositories;using Microsoft.EntityFrameworkCore;
namespace ITI.Business.Services;
public class CourseService(ITIContext context,IGenericRepository<Course> repository):ICourseService
{
 public Task<List<CourseReadDto>> GetAll()=>context.Courses.AsNoTracking().Include(x=>x.Topic).Select(x=>Map(x)).ToListAsync();public async Task<CourseReadDto?> GetById(int id){var x=await context.Courses.AsNoTracking().Include(c=>c.Topic).FirstOrDefaultAsync(c=>c.Id==id);return x is null?null:Map(x);}
 public async Task<CourseReadDto> Add(CourseCreateDto d){var id=(await context.Courses.MaxAsync(x=>(int?)x.Id)??0)+1;var x=new Course{Id=id,Name=d.Name,Duration=d.Duration,TopicId=d.TopicId};await repository.Add(x);await repository.Save();return (await GetById(id))!;}
 public async Task<bool> Update(int id,CourseUpdateDto d){var x=await repository.GetById(id);if(x is null)return false;(x.Name,x.Duration,x.TopicId)=(d.Name,d.Duration,d.TopicId);repository.Update(x);await repository.Save();return true;}public async Task<bool> Delete(int id){var x=await repository.GetById(id);if(x is null)return false;repository.Delete(x);await repository.Save();return true;}private static CourseReadDto Map(Course x)=>new(x.Id,x.Name,x.Duration,x.TopicId,x.Topic?.Name);
}
