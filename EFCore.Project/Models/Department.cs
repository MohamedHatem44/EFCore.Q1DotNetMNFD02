namespace EFCore.Project.Models
{
    public class Department
    {
        // EF Conventions
        /*------------------------------------------------------------------*/
        public int DepartmentId { get; set; }
        public required string DeptName { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        /*------------------------------------------------------------------*/
        public virtual ICollection<Instractor> Instractors { get; set; } = new HashSet<Instractor>();
        /*------------------------------------------------------------------*/
    }
}
