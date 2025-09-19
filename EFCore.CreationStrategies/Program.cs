using EFCore.CreationStrategies.Context;
using EFCore.CreationStrategies.Models;

namespace EFCore.CreationStrategy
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
            #region Creayion Strategy V01
            //// Remove DataBase And Make New
            //// Loss Data
            //// For Dev Time Only
            //db.Database.EnsureDeleted();
            //db.Database.EnsureCreated();
            #endregion
            /*------------------------------------------------------------------*/
            #region Creayion Strategy V02
            // Migration

            // Command
            // Step 1 => Add Migartion
            // 1- Add-Migartion <MigrationName>
            // Add-Migartion V01

            // Step 2 => Sync With DataBase
            // Update-DataBase

            // Migration
            // 1- Up
            // 2- Down
            #endregion
            /*------------------------------------------------------------------*/
            #region Department
            //Department d1 = new Department { DeptName = "A" };
            //Department d2 = new Department { DeptName = "B" };
            //Department d3 = new Department { DeptName = "C" };
            //db.AddRange(d1, d2, d3);
            //db.SaveChanges();
            #endregion
            /*------------------------------------------------------------------*/
            #region Guid
            //Test test = new Test { Id = Guid.NewGuid() ,  Name = "ITI" };
            //db.Add(test);
            //db.SaveChanges();

            //var q1 = db.TestTable.ToList();
            //foreach (var item in q1)
            //{
            //    Console.WriteLine($"Id: // {item.Id} //, Name: {item.Name}");
            //}
            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}
