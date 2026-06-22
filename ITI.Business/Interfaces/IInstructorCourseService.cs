using ITI.Business.DTOs.InstructorCourses;
namespace ITI.Business.Interfaces;
public interface IInstructorCourseService { Task<List<InstructorCourseReadDto>> GetInstructorCourses(int instructorId); Task<InstructorCourseReadDto?> AddInstructorCourse(int instructorId,int courseId,InstructorCourseCreateDto dto); Task<bool> UpdateEvaluation(int instructorId,int courseId,InstructorCourseUpdateDto dto); Task<bool> DeleteInstructorCourse(int instructorId,int courseId); }
