using ITI.Business.DTOs.Courses;
namespace ITI.Business.Interfaces;
public interface ICourseService { Task<List<CourseReadDto>> GetAll(); Task<CourseReadDto?> GetById(int id); Task<CourseReadDto> Add(CourseCreateDto dto); Task<bool> Update(int id,CourseUpdateDto dto); Task<bool> Delete(int id); }
