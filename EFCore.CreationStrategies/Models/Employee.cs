/// How To Write Model Class With EF RunTime
/// 1- EFConv
/// 2- DataAnnotations
/// 3- Fluent API
/// 4- External Class Conf
/// 

/// EFConvetions
/// 1- PK => Pr int => Id, ClassNameId
/// 2- Pk => By Default Identity
/// 3- Any Value Type => Not Null
/// 4- Any Reference Type => Allow Null
/// 5- String => nvarchar(Max) 2GB

/// Before C#8
/// Reference Type By Default Null
/// After C# 8
/// Non Nullable Reference Type => Fire Warning


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore.CreationStrategies.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }

        //[MaxLength(30)]
        // ? => Declare Prop As Nullable
        public string? Name { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Department")]
        public int DeptId { get; set; }
        public virtual Department Department { get; set; }
        /*------------------------------------------------------------------*/
    }
}
