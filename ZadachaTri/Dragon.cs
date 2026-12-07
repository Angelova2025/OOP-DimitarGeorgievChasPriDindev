using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaTri
{
    internal class Dragon : Character
    {
        public Dragon(string name) : base(name)
        {
        }
        public override void Speak()
        {
            Console.WriteLine($"Аз съм драконът {Name} и пазя съкровището си!");
        }
    }
}
