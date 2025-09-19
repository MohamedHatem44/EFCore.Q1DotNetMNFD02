namespace EFCore.OneToOnePP.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        public int CarId { get; set; }
        public int CarNumber { get; set; }
        /*------------------------------------------------------------------*/
        public virtual EmpCar EmpCar { get; set; } = null!;
        /*------------------------------------------------------------------*/
    }
}
