using ITI.Business.DTOs.StudentGrades;
namespace ITI.Business.Interfaces;
public interface IStudentGradeService { Task<List<StudentGradeReadDto>> GetStudentGrades(int studentId,int? instructorId=null); Task<StudentGradeReadDto?> AddGrade(int studentId,int courseId,StudentGradeCreateDto dto,int? instructorId=null); Task<bool> UpdateGrade(int studentId,int courseId,StudentGradeUpdateDto dto,int? instructorId=null); Task<bool> DeleteStudentCourse(int studentId,int courseId,int? instructorId=null); }
