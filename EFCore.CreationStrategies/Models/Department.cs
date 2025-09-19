using System.ComponentModel.DataAnnotations;

namespace EFCore.CreationStrategies.Models
{
    public class Department
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        [MaxLength(50)]
        public string DeptDesc { get; set; }
        public string DeptLoaction { get; set; }
        public required string DeptLoaction2 { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
        /*------------------------------------------------------------------*/
    }
}
