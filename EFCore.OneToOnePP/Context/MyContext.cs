using EFCore.OneToOnePP.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace EFCore.OneToOnePP.Context
{
    public class MyContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;Database=OneToOnePP;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<EmpCar>()
                .HasKey(e => new { e.EmployeeId, e.CarId });

            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Car> Cars { get; set; }
        public virtual DbSet<EmpCar> EmpCars { get; set; }
        #endregion
        /*------------------------------------------------------------------*/
    }
}
