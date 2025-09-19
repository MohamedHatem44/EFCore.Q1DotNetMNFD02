namespace EFCore.Project.Models
{
    public class Course
    {
        // Fluent API
        /*------------------------------------------------------------------*/
        public int Crs_Id { get; set; }
        public string? Name { get; set; }
        public string? Crs_Des { get; set; }
        public int Hours { get; set; }
        public DateTime? RegTime { get; set; } = DateTime.Now;
        /*------------------------------------------------------------------*/
        public virtual ICollection<Instractor> Instractors { get; set; } = new HashSet<Instractor>();
        /*------------------------------------------------------------------*/
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
        /*------------------------------------------------------------------*/
    }
}
