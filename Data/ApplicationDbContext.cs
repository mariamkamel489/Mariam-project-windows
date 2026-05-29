using Microsoft.EntityFrameworkCore;
using TrainingCenterMVC.Models;

namespace TrainingCenterMVC.Data
{
    /// <summary>
    /// Main Entity Framework Core DbContext for the Training Center application.
    /// Configures all entity relationships using Fluent API and provides seed data.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // DbSet properties
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseResult> CourseResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========================
            // Department Configuration
            // ========================
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Manager).IsRequired().HasMaxLength(100);
            });

            // ========================
            // Instructor Configuration
            // ========================
            modelBuilder.Entity<Instructor>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Name).IsRequired().HasMaxLength(100);
                entity.Property(i => i.Address).IsRequired().HasMaxLength(200);
                entity.Property(i => i.Salary).HasColumnType("decimal(18,2)");
                entity.Property(i => i.ImagePath).HasMaxLength(500);

                // Instructor -> Department (Many-to-One)
                entity.HasOne(i => i.Department)
                      .WithMany(d => d.Instructors)
                      .HasForeignKey(i => i.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Instructor -> Course (Many-to-One, optional)
                entity.HasOne(i => i.Course)
                      .WithMany(c => c.Instructors)
                      .HasForeignKey(i => i.CourseId)
                      .OnDelete(DeleteBehavior.SetNull)
                      .IsRequired(false);
            });

            // ========================
            // Trainee Configuration
            // ========================
            modelBuilder.Entity<Trainee>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Address).IsRequired().HasMaxLength(200);
                entity.Property(t => t.Grade).IsRequired().HasMaxLength(10);
                entity.Property(t => t.ImagePath).HasMaxLength(500);

                // Trainee -> Department (Many-to-One)
                entity.HasOne(t => t.Department)
                      .WithMany(d => d.Trainees)
                      .HasForeignKey(t => t.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ========================
            // Course Configuration
            // ========================
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(150);

                // Course -> Department (Many-to-One)
                entity.HasOne(c => c.Department)
                      .WithMany(d => d.Courses)
                      .HasForeignKey(c => c.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ============================
            // CourseResult Configuration
            // ============================
            modelBuilder.Entity<CourseResult>(entity =>
            {
                entity.HasKey(cr => cr.Id);

                // CourseResult -> Course (Many-to-One)
                entity.HasOne(cr => cr.Course)
                      .WithMany(c => c.CourseResults)
                      .HasForeignKey(cr => cr.CourseId)
                      .OnDelete(DeleteBehavior.Cascade);

                // CourseResult -> Trainee (Many-to-One)
                entity.HasOne(cr => cr.Trainee)
                      .WithMany(t => t.CourseResults)
                      .HasForeignKey(cr => cr.TraineeId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Unique constraint: one result per trainee per course
                entity.HasIndex(cr => new { cr.CourseId, cr.TraineeId }).IsUnique();
            });

            // ========================
            // Seed Data
            // ========================
            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Computer Science", Manager = "Dr. Sarah Johnson" },
                new Department { Id = 2, Name = "Information Technology", Manager = "Prof. Michael Chen" },
                new Department { Id = 3, Name = "Data Science", Manager = "Dr. Emily Rodriguez" },
                new Department { Id = 4, Name = "Cybersecurity", Manager = "Prof. James Wilson" }
            );

            // Seed Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Introduction to Programming", Degree = 100, MinDegree = 50, Hours = 40, DepartmentId = 1 },
                new Course { Id = 2, Name = "Database Systems", Degree = 100, MinDegree = 50, Hours = 35, DepartmentId = 1 },
                new Course { Id = 3, Name = "Web Development", Degree = 100, MinDegree = 55, Hours = 45, DepartmentId = 2 },
                new Course { Id = 4, Name = "Network Administration", Degree = 100, MinDegree = 60, Hours = 30, DepartmentId = 2 },
                new Course { Id = 5, Name = "Machine Learning", Degree = 100, MinDegree = 65, Hours = 50, DepartmentId = 3 },
                new Course { Id = 6, Name = "Ethical Hacking", Degree = 100, MinDegree = 70, Hours = 40, DepartmentId = 4 }
            );

            // Seed Instructors
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, Name = "Dr. Alice Thompson", Salary = 5500m, Address = "123 Oak Street, New York", DepartmentId = 1, CourseId = 1 },
                new Instructor { Id = 2, Name = "Prof. Bob Martinez", Salary = 6000m, Address = "456 Pine Avenue, Boston", DepartmentId = 1, CourseId = 2 },
                new Instructor { Id = 3, Name = "Dr. Carol Lee", Salary = 5800m, Address = "789 Elm Road, Chicago", DepartmentId = 2, CourseId = 3 },
                new Instructor { Id = 4, Name = "Prof. David Brown", Salary = 5200m, Address = "321 Maple Lane, Houston", DepartmentId = 2, CourseId = 4 },
                new Instructor { Id = 5, Name = "Dr. Eva Nguyen", Salary = 6500m, Address = "654 Cedar Blvd, Seattle", DepartmentId = 3, CourseId = 5 },
                new Instructor { Id = 6, Name = "Prof. Frank Adams", Salary = 6200m, Address = "987 Birch Drive, Miami", DepartmentId = 4, CourseId = 6 }
            );

            // Seed Trainees
            modelBuilder.Entity<Trainee>().HasData(
                new Trainee { Id = 1, Name = "Alex Johnson", Address = "10 Main St, New York", Grade = "A", DepartmentId = 1 },
                new Trainee { Id = 2, Name = "Bella Smith", Address = "20 Broad Ave, Boston", Grade = "B+", DepartmentId = 1 },
                new Trainee { Id = 3, Name = "Carlos Gomez", Address = "30 High St, Chicago", Grade = "A-", DepartmentId = 2 },
                new Trainee { Id = 4, Name = "Diana Prince", Address = "40 River Rd, Houston", Grade = "B", DepartmentId = 2 },
                new Trainee { Id = 5, Name = "Ethan Hunt", Address = "50 Park Blvd, Seattle", Grade = "A+", DepartmentId = 3 },
                new Trainee { Id = 6, Name = "Fiona Green", Address = "60 Lake Dr, Miami", Grade = "C+", DepartmentId = 3 },
                new Trainee { Id = 7, Name = "George White", Address = "70 Hill Ln, Phoenix", Grade = "B-", DepartmentId = 4 },
                new Trainee { Id = 8, Name = "Hannah Davis", Address = "80 Valley Way, Denver", Grade = "A", DepartmentId = 4 }
            );

            // Seed CourseResults
            modelBuilder.Entity<CourseResult>().HasData(
                new CourseResult { Id = 1, Degree = 85, CourseId = 1, TraineeId = 1 },
                new CourseResult { Id = 2, Degree = 72, CourseId = 2, TraineeId = 1 },
                new CourseResult { Id = 3, Degree = 90, CourseId = 1, TraineeId = 2 },
                new CourseResult { Id = 4, Degree = 88, CourseId = 3, TraineeId = 3 },
                new CourseResult { Id = 5, Degree = 76, CourseId = 4, TraineeId = 3 },
                new CourseResult { Id = 6, Degree = 65, CourseId = 3, TraineeId = 4 },
                new CourseResult { Id = 7, Degree = 95, CourseId = 5, TraineeId = 5 },
                new CourseResult { Id = 8, Degree = 55, CourseId = 5, TraineeId = 6 },
                new CourseResult { Id = 9, Degree = 78, CourseId = 6, TraineeId = 7 },
                new CourseResult { Id = 10, Degree = 92, CourseId = 6, TraineeId = 8 }
            );
        }
    }
}
