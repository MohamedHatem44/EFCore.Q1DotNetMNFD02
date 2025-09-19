namespace EFCore.OneToOneTP.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        // Nav Prop
        public virtual Car Car { get; set; } = null!;
        /*------------------------------------------------------------------*/
    }
}
