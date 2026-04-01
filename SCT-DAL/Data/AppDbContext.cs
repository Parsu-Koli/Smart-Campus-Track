using Microsoft.EntityFrameworkCore;
using SCT_DAL.Models;

namespace SCT_DAL.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {

        // DbSets
        public DbSet<Hod> Hods { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<TeacherAttendance> TeacherAttendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----------------------------
            // HOD → Course (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Hod)
                .WithMany(h => h.Courses)
                .HasForeignKey(c => c.HodId)
                .OnDelete(DeleteBehavior.Restrict);

            //-----------------------------
            // HOD → Teacher (One-to-Many)
            //-----------------------------
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Hod)
                .WithMany()                   
                .HasForeignKey("HodId")    
                .OnDelete(DeleteBehavior.Restrict);

             

            // ----------------------------
            // Course → Class (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Class>()
                .HasOne(cl => cl.Course)
                .WithMany(c => c.Classes)
                .HasForeignKey(cl => cl.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Class → Student (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Class → Teacher (Many-to-Many)
            // ----------------------------
            modelBuilder.Entity<Class>()
                .HasMany(c => c.Teachers)
                .WithMany(t => t.Classes)
                .UsingEntity<Dictionary<string, object>>(
                    "ClassTeacher",
                    j => j.HasOne<Teacher>().WithMany().HasForeignKey("TeacherId").OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<Class>().WithMany().HasForeignKey("ClassId").OnDelete(DeleteBehavior.Cascade),
                    j => j.HasKey("ClassId", "TeacherId")
                );

            // ----------------------------
            // Teacher → Subject (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Teacher)
                .WithMany(t => t.Subjects)
                .HasForeignKey(s => s.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Class → Subject (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Class)
                .WithMany(c => c.Subjects)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Class → Schedule (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Class)
                .WithMany(c => c.Schedules)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Subject → Schedule (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Subject)
                .WithMany(sub => sub.Schedules)
                .HasForeignKey(s => s.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Student → Attendance (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Class → Attendance (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Class)
                .WithMany()
                .HasForeignKey(a => a.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Subject → Attendance (One-to-Many)
            // ----------------------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Subject)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department → HOD
            modelBuilder.Entity<Hod>()
                .HasOne(h => h.Department)
                .WithMany(d => d.Hods)
                .HasForeignKey(h => h.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department → Course
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department → Class (optional but good)
            modelBuilder.Entity<Class>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Classes)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Teacher → TeacherAttendance
            // ----------------------------
            modelBuilder.Entity<TeacherAttendance>()
                .HasOne(t => t.Teacher)
                .WithMany(t => t.TeacherAttendances)
                .HasForeignKey(t => t.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Class → TeacherAttendance
            // ----------------------------
            modelBuilder.Entity<TeacherAttendance>()
                .HasOne(t => t.Class)
                .WithMany(c => c.TeacherAttendances)
                .HasForeignKey(t => t.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // TeacherAttendance -> Schedule
            modelBuilder.Entity<TeacherAttendance>()
                .HasOne(ta => ta.Schedule)
                .WithMany()
                .HasForeignKey(ta => ta.ScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            // StudentAttendance -> Schedule (if you want to track periods)
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Subject)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Optional: Add composite unique for Schedule (Class + Day + Period)
            modelBuilder.Entity<Schedule>()
                .HasIndex(s => new { s.ClassId, s.Day, s.Period })
                .IsUnique();
        }
    }
}