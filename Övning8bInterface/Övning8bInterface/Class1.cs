using System;
using System.Collections.Generic;
using System.Text;

namespace Övning8bInterface
{
    internal class Class1 : Iface1, Iface2
    {

        void Iface1.Run()
        {
            Console.WriteLine("Run med void körs");
        }


        int Iface2.Run()
        {
            int seven = 7;
            return seven;
           
        }
    }
}
