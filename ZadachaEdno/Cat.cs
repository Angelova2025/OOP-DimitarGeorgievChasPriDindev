using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaEdno
{
    internal class Cat : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("Мяу!");
        }
    }
}
