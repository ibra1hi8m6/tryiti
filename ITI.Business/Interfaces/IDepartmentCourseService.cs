using ITI.Business.DTOs.DepartmentCourses;
namespace ITI.Business.Interfaces;
public interface IDepartmentCourseService { Task<List<DepartmentCourseReadDto>> GetDepartmentCourses(int departmentId); }
