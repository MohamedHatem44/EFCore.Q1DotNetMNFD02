using EFCore.OneToOneTP.Context;

namespace EFCore.OneToOneTP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Context
            MyContext db = new MyContext();
            #endregion
        }
    }
}
