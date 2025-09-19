using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore.CreationStrategies.Models
{
    //[Table("ITI_Table")]
    public class Test
    {
        /*------------------------------------------------------------------*/
        //[DatabaseGenerated(DatabaseGeneratedOption.None)]
        //public int Id { get; set; }
        // A globally unique identifier (GUID)
        // is a 128-bit identifier that is globally unique and generated using an algorithm
        public Guid Id { get; set; }

        [Column("D2_Name")] // Rename In DataBase
        //[DisplayName("Student Name")] // Later in MVC
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
    }
}
