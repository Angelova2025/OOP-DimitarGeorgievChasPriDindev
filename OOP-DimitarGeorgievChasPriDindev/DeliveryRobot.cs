using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_DimitarGeorgievChasPriDindev
{
    internal class DeliveryRobot : Robot
    {
        private int room;
        public int Room
        {
            get { return room; }
            set { room = value; }
        }
        public DeliveryRobot(string name, int room) : base(name)
        {
            this.room = room;
        }
        public void Deliver()
        {
            Console.WriteLine($"Доставям пратката в стая {room}");
        }
    }
}
