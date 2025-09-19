using EFCore.CreationStrategies.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.CreationStrategies.Context
{
    public class MyContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=EFCoreDay02;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fluent API
            // Ont To Many
            // From Employee Side
            //modelBuilder.Entity<Employee>()
            //    .HasOne(e => e.Department)
            //    .WithMany(d => d.Employees)
            //    .HasForeignKey(e => e.DeptId);

            //modelBuilder
            //    .Entity<Test>()
            //    .ToTable("ITI_Table");

            //modelBuilder
            //    .Entity<Test>()
            //    .Property(e => e.Name)
            //    .HasColumnName("Std_Name");

            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        // By Default EFCore => Lazy Loading
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Test> TestTable { get; set; }
        #endregion
        /*------------------------------------------------------------------*/
    }
}
