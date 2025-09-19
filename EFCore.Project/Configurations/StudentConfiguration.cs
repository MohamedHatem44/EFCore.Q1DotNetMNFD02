using EFCore.Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore.Project.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        /*------------------------------------------------------------------*/
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // Fluent API
            builder
                .HasKey(s => s.StdId);

            builder
                .Property(s => s.StdName)
                .HasMaxLength(30);

            builder
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DeptId);
        }
        /*------------------------------------------------------------------*/
    }
}
