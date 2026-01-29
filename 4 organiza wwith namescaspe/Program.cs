// See https://aka.ms/new-console-template for more information
using Menu;
using Change;
namespace App
{
    internal class PrograM
    {
        static void Main ()
        {
            bool running = true;
            while (running)
            {
                Menutime.Display();

                Console.WriteLine("choose a number ");
                string decision = Console.ReadLine();
                if (!int.TryParse(decision,out int result))
                {
                    Console.WriteLine("choose a number -_-");
                    continue;
                }
                switch(result)
                {
                    case 1:
                        Update.ViewAcount();
                        break;
                    case 2:
                        Update.UpdateAccount();
                        break;
                    case 3:
                        running=false;
                        Console.WriteLine("BYE BYE ");
                        break;
                   

                }

            }
        }
    }
}