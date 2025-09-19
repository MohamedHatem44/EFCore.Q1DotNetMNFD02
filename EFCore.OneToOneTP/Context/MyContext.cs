using EFCore.OneToOneTP.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace EFCore.OneToOneTP.Context
{
    public class MyContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=OneToOneTP;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<Employee>()
                .HasOne(e => e.Car)
                .WithOne(c => c.Employee)
                .HasForeignKey<Car>(r => r.EmployeeId);

            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Car> Cars { get; set; }
        #endregion
        /*------------------------------------------------------------------*/
    }
}
