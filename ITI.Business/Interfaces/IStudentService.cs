using ITI.Business.DTOs.Students;
namespace ITI.Business.Interfaces;
public interface IStudentService { Task<List<StudentReadDto>> GetAll(); Task<StudentReadDto?> GetById(int id); Task<StudentReadDto> Add(StudentCreateDto dto); Task<bool> Update(int id,StudentUpdateDto dto); Task<bool> Delete(int id); }
