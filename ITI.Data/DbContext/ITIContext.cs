using ITI.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ITI.Data.DbContext;

public class ITIContext(DbContextOptions<ITIContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();
    public DbSet<InstructorCourse> InstructorCourses => Set<InstructorCourse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("St_Id").ValueGeneratedNever();
            entity.Property(x => x.FirstName).HasColumnName("St_Fname").HasMaxLength(50);
            entity.Property(x => x.LastName).HasColumnName("St_Lname").HasMaxLength(50);
            entity.Property(x => x.Address).HasColumnName("St_Address").HasMaxLength(100);
            entity.Property(x => x.Age).HasColumnName("St_Age");
            entity.Property(x => x.DepartmentId).HasColumnName("Dept_Id");
            entity.Property(x => x.SupervisorId).HasColumnName("St_super");
            entity.HasOne(x => x.Department).WithMany(x => x.Students).HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.Supervisor).WithMany(x => x.SupervisedStudents).HasForeignKey(x => x.SupervisorId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("Dept_Id").ValueGeneratedNever();
            entity.Property(x => x.Name).HasColumnName("Dept_Name").HasMaxLength(50);
            entity.Property(x => x.Description).HasColumnName("Dept_Desc").HasMaxLength(100);
            entity.Property(x => x.Location).HasColumnName("Dept_Location").HasMaxLength(50);
            entity.Property(x => x.ManagerId).HasColumnName("Dept_Manager");
            entity.Property(x => x.ManagerHireDate).HasColumnName("Manager_hiredate").HasColumnType("date");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Course");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("Crs_Id").ValueGeneratedNever();
            entity.Property(x => x.Name).HasColumnName("Crs_Name").HasMaxLength(50);
            entity.Property(x => x.Duration).HasColumnName("Crs_Duration");
            entity.Property(x => x.TopicId).HasColumnName("Top_Id");
            entity.HasOne(x => x.Topic).WithMany(x => x.Courses).HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.ToTable("Instructor");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("Ins_Id").ValueGeneratedNever();
            entity.Property(x => x.Name).HasColumnName("Ins_Name").HasMaxLength(50);
            entity.Property(x => x.Degree).HasColumnName("Ins_Degree").HasMaxLength(50);
            entity.Property(x => x.Salary).HasColumnName("Salary").HasColumnType("money");
            entity.Property(x => x.DepartmentId).HasColumnName("Dept_Id");
            entity.HasOne(x => x.Department).WithMany(x => x.Instructors).HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.ToTable("Topic");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("Top_Id").ValueGeneratedNever();
            entity.Property(x => x.Name).HasColumnName("Top_Name").HasMaxLength(50);
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.ToTable("Stud_Course");
            entity.HasKey(x => new { x.CourseId, x.StudentId });
            entity.Property(x => x.CourseId).HasColumnName("Crs_Id");
            entity.Property(x => x.StudentId).HasColumnName("St_Id");
            entity.Property(x => x.Grade).HasColumnName("Grade");
            entity.HasOne(x => x.Student).WithMany(x => x.StudentCourses).HasForeignKey(x => x.StudentId);
            entity.HasOne(x => x.Course).WithMany(x => x.StudentCourses).HasForeignKey(x => x.CourseId);
        });

        modelBuilder.Entity<InstructorCourse>(entity =>
        {
            entity.ToTable("Ins_Course");
            entity.HasKey(x => new { x.InstructorId, x.CourseId });
            entity.Property(x => x.InstructorId).HasColumnName("Ins_Id");
            entity.Property(x => x.CourseId).HasColumnName("Crs_Id");
            entity.Property(x => x.Evaluation).HasColumnName("Evaluation").HasMaxLength(50);
            entity.HasOne(x => x.Instructor).WithMany(x => x.InstructorCourses).HasForeignKey(x => x.InstructorId);
            entity.HasOne(x => x.Course).WithMany(x => x.InstructorCourses).HasForeignKey(x => x.CourseId);
        });

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.StudentId).IsUnique().HasFilter("[StudentId] IS NOT NULL");
            entity.HasIndex(x => x.InstructorId).IsUnique().HasFilter("[InstructorId] IS NOT NULL");
            entity.HasOne(x => x.Student).WithOne().HasForeignKey<ApplicationUser>(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Instructor).WithOne().HasForeignKey<ApplicationUser>(x => x.InstructorId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
