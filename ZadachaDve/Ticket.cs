using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaDve
{
    internal class Ticket
    {
        private string showName;
        private decimal price;
        public string ShowName
        {
            get { return showName; }
            set { showName = value; }
        }
        public decimal Price
        {
            get { return price; }
            set { price = value; }
        }
        public Ticket(string showName, decimal price)
        {
            this.showName = showName;
            this.price = price;
        }
        public void PrintTicket() 
        {
            Console.WriteLine($"Прожекция: {showName}");
            Console.WriteLine($"Цена: {price.ToString("C", new System.Globalization.CultureInfo("de-DE"))}");
        }

    }
}
