using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaPet
{
    internal class CleaningRobot : IRobot
    {
        private string name;
        public CleaningRobot(string name)
        {
            this.name = name;
        }
        public void Work()
        {
            Console.WriteLine($"{name} мие пода");
        }

    }
}
