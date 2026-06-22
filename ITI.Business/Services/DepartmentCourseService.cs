using ITI.Business.DTOs.DepartmentCourses;using ITI.Business.Interfaces;using ITI.Data.DbContext;using Microsoft.EntityFrameworkCore;
namespace ITI.Business.Services;
public class DepartmentCourseService(ITIContext context):IDepartmentCourseService
{
 public async Task<List<DepartmentCourseReadDto>> GetDepartmentCourses(int id){var rows=await context.InstructorCourses.AsNoTracking().Where(x=>x.Instructor.DepartmentId==id).Select(x=>new DepartmentCourseReadDto(x.CourseId,x.Course.Name,x.Course.Duration,x.Course.TopicId,x.Course.Topic!=null?x.Course.Topic.Name:null)).ToListAsync();return rows.GroupBy(x=>x.Id).Select(x=>x.First()).ToList();}
}
