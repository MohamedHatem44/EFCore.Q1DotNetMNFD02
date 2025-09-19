using EFCore.ManyToManyV02.Context;
using EFCore.ManyToManyV02.Models;

namespace EFCore.ManyToManyV02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*------------------------------------------------------------------*/
            #region Context
            MyContext db = new MyContext();
            #endregion
            /*------------------------------------------------------------------*/
            #region Add Data
            //Student s1 = new Student { Name = "Ali" };
            //db.Add(s1);

            //Course c1 = new Course { Crs_Name = "C#", Crs_hr = 3 };
            //db.Add(c1);

            //db.SaveChanges();

            StudentCourse sc1 = new StudentCourse { CourseId = 1, StudentId = 1 };
            db.Add(sc1);
            db.SaveChanges();
            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}
