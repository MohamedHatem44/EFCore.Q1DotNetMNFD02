using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore.Project.Models
{
    public class Instractor
    {
        // DataAnnotations
        /*------------------------------------------------------------------*/
        [Key]
        public int Ins_Id { get; set; }

        [Required]
        [StringLength(100)]
        [MinLength(3, ErrorMessage = "Min Length is 3")]
        public required string Name { get; set; }

        [Range(2000, 3000)]
        [Column(TypeName = "decimal(8,2)")] // => Total 8 123456.78
        public decimal Salary { get; set; }

        [MaxLength(100)]
        [MinLength(3)]
        public string? Address { get; set; }

        [MaxLength(100)]
        [EmailAddress] // For Validation // Validate Email Address Format
        public string? Email { get; set; }
        /*------------------------------------------------------------------*/
        [NotMapped]
        public DateTime RegTime { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Department")]
        public int DeptId { get; set; }
        public virtual Department Department { get; set; } = null!;
        /*------------------------------------------------------------------*/
        public virtual Car Car { get; set; } = null!;
        /*------------------------------------------------------------------*/
        public virtual ICollection<Course> Courses { get; set; } = new HashSet<Course>();
        /*------------------------------------------------------------------*/
    }
}
