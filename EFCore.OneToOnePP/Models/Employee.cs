namespace EFCore.OneToOnePP.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual EmpCar EmpCar { get; set; } = null!;
        /*------------------------------------------------------------------*/
    }
}
