using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Change
{
    public class Update
    {
        public static void ViewAcount()
        {
            Console.WriteLine("NameL:Manolo");
            Console.WriteLine("Status Active");
        }
        public static void UpdateAccount()
        {
            Console.WriteLine("Enter a new name:");
            string NewName=Console.ReadLine();

            if (string.IsNullOrEmpty(NewName) )
             {
                Console.WriteLine("you need to write your nAame");
                return;
             }
            Console.WriteLine($"ACCOUNT UPDATE NEW NAME : {NewName}");
                
        }
    }
}
