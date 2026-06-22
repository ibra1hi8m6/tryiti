using ITI.Business.DTOs.InstructorCourses;using ITI.Business.Interfaces;using ITI.Data.DbContext;using ITI.Data.Models;using Microsoft.EntityFrameworkCore;
namespace ITI.Business.Services;
public class InstructorCourseService(ITIContext context):IInstructorCourseService
{
 public Task<List<InstructorCourseReadDto>> GetInstructorCourses(int id)=>context.InstructorCourses.AsNoTracking().Include(x=>x.Instructor).Include(x=>x.Course).Where(x=>x.InstructorId==id).Select(x=>new InstructorCourseReadDto(x.InstructorId,x.Instructor.Name,x.CourseId,x.Course.Name,x.Evaluation)).ToListAsync();
 public async Task<InstructorCourseReadDto?> AddInstructorCourse(int id,int courseId,InstructorCourseCreateDto d){if(await context.InstructorCourses.FindAsync(id,courseId)!=null||!await context.Instructors.AnyAsync(x=>x.Id==id)||!await context.Courses.AnyAsync(x=>x.Id==courseId))return null;context.Add(new InstructorCourse{InstructorId=id,CourseId=courseId,Evaluation=d.Evaluation});await context.SaveChangesAsync();return (await GetInstructorCourses(id)).First(x=>x.CourseId==courseId);}
 public async Task<bool> UpdateEvaluation(int id,int courseId,InstructorCourseUpdateDto d){var x=await context.InstructorCourses.FindAsync(id,courseId);if(x is null)return false;x.Evaluation=d.Evaluation;await context.SaveChangesAsync();return true;}public async Task<bool> DeleteInstructorCourse(int id,int courseId){var x=await context.InstructorCourses.FindAsync(id,courseId);if(x is null)return false;context.Remove(x);await context.SaveChangesAsync();return true;}
}
