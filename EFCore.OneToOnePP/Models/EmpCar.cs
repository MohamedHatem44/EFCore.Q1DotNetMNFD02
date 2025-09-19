using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore.OneToOnePP.Models
{
    public class EmpCar
    {
        /*------------------------------------------------------------------*/
        // Relation With Table Employee
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Table Car
        [ForeignKey("Car")]
        public int CarId { get; set; }
        public virtual Car Car { get; set; }
        /*------------------------------------------------------------------*/
    }
}
