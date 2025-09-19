namespace EFCore.Project.Models
{
    public class Student
    {
        // Using External Class Configuration [Fluent API]
        /*------------------------------------------------------------------*/
        public int StdId { get; set; }
        public required string StdName { get; set; }
        public int Age { get; set; }
        public DateOnly? DOB { get; set; }
        public string? Email { get; set; }
        /*------------------------------------------------------------------*/
        public int DeptId { get; set; }
        public virtual Department Department { get; set; } = null!;
        /*------------------------------------------------------------------*/
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
        /*------------------------------------------------------------------*/
    }
}
