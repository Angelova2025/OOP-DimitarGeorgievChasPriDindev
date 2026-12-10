using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaPet
{
    internal class LibraryRobot : IRobot
    {
        private string name;
        public LibraryRobot(string name)
        {
            this.name = name;
        }
        public void Work()
        {
            Console.WriteLine($"{name} подрежда книги");
        }
    }  
}
