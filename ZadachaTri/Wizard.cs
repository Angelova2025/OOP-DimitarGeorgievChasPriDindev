using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaTri
{
    internal class Wizard : Character
    {
        public Wizard(string name) : base(name)
        {
        }
        public override void Speak()
        {
            Console.WriteLine($"Аз съм магьосникът {Name} и мога да използвам магия!");
        }
    }
}
