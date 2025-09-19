using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore.OneToOneTP.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public int CarNumber { get; set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; } = null!;
    }
}
