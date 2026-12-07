using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_DimitarGeorgievChasPriDindev
{
    internal class Robot
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public Robot(string name)
        {
            this.name = name;
        }
        public void Introduce()
        {
            Console.WriteLine($"Името ми е {name}.");
        }
    }
}
