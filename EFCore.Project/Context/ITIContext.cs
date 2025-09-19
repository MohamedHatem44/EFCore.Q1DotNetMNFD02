using EFCore.Project.Configurations;
using EFCore.Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Project.Context
{
    public class ITIContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=ITIProjectMNF;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<StudentCourse>()
                .HasKey(x => new { x.StudentId, x.CourseId });

            // Legacy Old Tec
            #region Course
            //modelBuilder
            //    .Entity<Course>()
            //    .HasKey(c => c.Crs_Id);

            //modelBuilder
            //    .Entity<Course>()
            //    .Ignore(c => c.RegTime);

            //modelBuilder
            //    .Entity<Course>()
            //    .Property(c => c.Name)
            //    .HasMaxLength(30);

            //modelBuilder
            //    .Entity<Course>()
            //    .Property(c => c.Crs_Des)
            //    .HasMaxLength(30); 
            #endregion


            #region New Tec
            modelBuilder.Entity<Course>(c =>
            {
                // Course
                c.HasKey(c => c.Crs_Id);

                c.Property(c => c.Name)
                    .HasMaxLength(30)
                    .IsRequired();

                c.Property(c => c.Crs_Des)
                    .HasColumnName("Description")
                    .HasMaxLength(50)
                    .IsRequired();
            });
            #endregion

            //modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ITIContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        public virtual DbSet<Car> Cars { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Instractor> Instractors { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<StudentCourse> StudentCourses { get; set; }
        #endregion
        /*------------------------------------------------------------------*/
    }
}
