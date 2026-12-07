using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_DimitarGeorgievChasPriDindev
{
    internal class RobotLibrariran : Robot
    {
        private string title;
        public string Title
        {
            get { return title; }
            set { title = value; }
        }
        public RobotLibrariran(string name, string title) : base(name)
        {
            this.title = title;
            
        }
        public void TitleOfBook()
        {
            Console.WriteLine($"Книгата е {title}");
        }
    }
}
