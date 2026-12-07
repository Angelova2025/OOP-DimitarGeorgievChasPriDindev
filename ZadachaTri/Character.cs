using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaTri
{
    internal class Character
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public Character(string name)
        {
            this.name = name;
        }
        public virtual void Speak()
        {
            Console.WriteLine($"Името ми е {name}.");
        }
    }
}
