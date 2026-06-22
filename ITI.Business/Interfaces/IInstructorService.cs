using ITI.Business.DTOs.Instructors;
namespace ITI.Business.Interfaces;
public interface IInstructorService { Task<List<InstructorReadDto>> GetAll(); Task<InstructorReadDto?> GetById(int id); Task<InstructorReadDto> Add(InstructorCreateDto dto); Task<bool> Update(int id,InstructorUpdateDto dto); Task<bool> Delete(int id); }
