using ITI.Business.DTOs.Departments;using ITI.Business.Interfaces;using ITI.Data.DbContext;using ITI.Data.Models;using ITI.Data.Repositories;using Microsoft.EntityFrameworkCore;
namespace ITI.Business.Services;
public class DepartmentService(ITIContext context,IGenericRepository<Department> repository):IDepartmentService
{
 public Task<List<DepartmentReadDto>> GetAll()=>context.Departments.AsNoTracking().Select(x=>Map(x)).ToListAsync();public async Task<DepartmentReadDto?> GetById(int id){var x=await repository.GetById(id);return x is null?null:Map(x);}
 public async Task<DepartmentReadDto> Add(DepartmentCreateDto d){var id=(await context.Departments.MaxAsync(x=>(int?)x.Id)??0)+1;var x=new Department{Id=id,Name=d.Name,Description=d.Description,Location=d.Location,ManagerId=d.ManagerId,ManagerHireDate=d.ManagerHireDate};await repository.Add(x);await repository.Save();return Map(x);}
 public async Task<bool> Update(int id,DepartmentUpdateDto d){var x=await repository.GetById(id);if(x is null)return false;(x.Name,x.Description,x.Location,x.ManagerId,x.ManagerHireDate)=(d.Name,d.Description,d.Location,d.ManagerId,d.ManagerHireDate);repository.Update(x);await repository.Save();return true;}
 public async Task<bool> Delete(int id){var x=await repository.GetById(id);if(x is null)return false;repository.Delete(x);await repository.Save();return true;}private static DepartmentReadDto Map(Department x)=>new(x.Id,x.Name,x.Description,x.Location,x.ManagerId,x.ManagerHireDate);
}
