using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore.ManyToManyV02.Models
{
    //[PrimaryKey("StudentId", "CourseId")]
    public class StudentCourse
    {
        /*------------------------------------------------------------------*/
        // Relation With Student
        [ForeignKey("Student")]
        //[Key] XXXXXXXXXXXXXXXX
        public int StudentId { get; set; }
        public Student Student { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Course
        [ForeignKey("Course")]
        //[Key] XXXXXXXXXXXXXXXX
        public int CourseId { get; set; }
        public Course Course { get; set; }
        /*------------------------------------------------------------------*/
        public int Grade { get; set; }
        /*------------------------------------------------------------------*/
    }
}
