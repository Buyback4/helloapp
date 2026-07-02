using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace helloapp_black
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hello everyone");
            greetWhite();
            greetBlack();
        }
        static void greetWhite()
        {
            Console.WriteLine("hello white");
        }

        static void greetBlack()
        { 
            Console.WriteLine("hello black");
        }
    }
}
