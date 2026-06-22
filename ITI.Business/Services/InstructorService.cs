using ITI.Business.DTOs.Instructors;using ITI.Business.Interfaces;using ITI.Data.DbContext;using ITI.Data.Models;using ITI.Data.Repositories;using Microsoft.EntityFrameworkCore;
namespace ITI.Business.Services;
public class InstructorService(ITIContext context,IGenericRepository<Instructor> repository):IInstructorService
{
 public Task<List<InstructorReadDto>> GetAll()=>context.Instructors.AsNoTracking().Include(x=>x.Department).Select(x=>Map(x)).ToListAsync();public async Task<InstructorReadDto?> GetById(int id){var x=await context.Instructors.AsNoTracking().Include(i=>i.Department).FirstOrDefaultAsync(i=>i.Id==id);return x is null?null:Map(x);}
 public async Task<InstructorReadDto> Add(InstructorCreateDto d){var id=(await context.Instructors.MaxAsync(x=>(int?)x.Id)??0)+1;var x=new Instructor{Id=id,Name=d.Name,Degree=d.Degree,Salary=d.Salary,DepartmentId=d.DepartmentId};await repository.Add(x);await repository.Save();return (await GetById(id))!;}
 public async Task<bool> Update(int id,InstructorUpdateDto d){var x=await repository.GetById(id);if(x is null)return false;(x.Name,x.Degree,x.Salary,x.DepartmentId)=(d.Name,d.Degree,d.Salary,d.DepartmentId);repository.Update(x);await repository.Save();return true;}public async Task<bool> Delete(int id){var x=await repository.GetById(id);if(x is null)return false;repository.Delete(x);await repository.Save();return true;}private static InstructorReadDto Map(Instructor x)=>new(x.Id,x.Name,x.Degree,x.Salary,x.DepartmentId,x.Department?.Name);
}
