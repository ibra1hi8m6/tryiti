using ITI.Business.DTOs.Departments;
namespace ITI.Business.Interfaces;
public interface IDepartmentService { Task<List<DepartmentReadDto>> GetAll(); Task<DepartmentReadDto?> GetById(int id); Task<DepartmentReadDto> Add(DepartmentCreateDto dto); Task<bool> Update(int id,DepartmentUpdateDto dto); Task<bool> Delete(int id); }
