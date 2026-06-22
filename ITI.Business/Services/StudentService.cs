using ITI.Business.DTOs.Students;
using ITI.Business.Interfaces;
using ITI.Data.DbContext;
using ITI.Data.Models;
using ITI.Data.Repositories;
using Microsoft.EntityFrameworkCore;
namespace ITI.Business.Services;
public class StudentService(ITIContext context,IGenericRepository<Student> repository):IStudentService
{
 public Task<List<StudentReadDto>> GetAll()=>context.Students.AsNoTracking().Include(x=>x.Department).Select(x=>Map(x)).ToListAsync();
 public async Task<StudentReadDto?> GetById(int id){var x=await context.Students.AsNoTracking().Include(s=>s.Department).FirstOrDefaultAsync(s=>s.Id==id);return x is null?null:Map(x);}
 public async Task<StudentReadDto> Add(StudentCreateDto d){var id=(await context.Students.MaxAsync(x=>(int?)x.Id)??0)+1;var x=new Student{Id=id,FirstName=d.FirstName,LastName=d.LastName,Address=d.Address,Age=d.Age,DepartmentId=d.DepartmentId,SupervisorId=d.SupervisorId};await repository.Add(x);await repository.Save();return (await GetById(id))!;}
 public async Task<bool> Update(int id,StudentUpdateDto d){var x=await repository.GetById(id);if(x is null)return false;(x.FirstName,x.LastName,x.Address,x.Age,x.DepartmentId,x.SupervisorId)=(d.FirstName,d.LastName,d.Address,d.Age,d.DepartmentId,d.SupervisorId);repository.Update(x);await repository.Save();return true;}
 public async Task<bool> Delete(int id){var x=await repository.GetById(id);if(x is null)return false;repository.Delete(x);await repository.Save();return true;}
 private static StudentReadDto Map(Student x)=>new(x.Id,x.FirstName,x.LastName,$"{x.FirstName} {x.LastName}".Trim(),x.Address,x.Age,x.DepartmentId,x.Department?.Name,x.SupervisorId);
}
