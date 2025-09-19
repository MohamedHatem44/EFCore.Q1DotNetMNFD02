using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore.Project.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        public int CarId { get; set; }
        public int CarNumber { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Instractor")]
        public int InstractorId { get; set; }
        public virtual Instractor Instractor { get; set; } = null!;
        /*------------------------------------------------------------------*/
    }
}
