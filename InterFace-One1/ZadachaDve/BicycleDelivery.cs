using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaDve
{
    internal class BicycleDelivery : IDelivery
    {
        public void Deliver(string address)
        {
            Console.WriteLine($"Delivering to {address} by bicycle.");
        }
    }
}
