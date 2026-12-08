using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ZadachaChetiri
{
    internal class CargoRover : Rover
    {
        public int CargoKg { get; set; }

        public CargoRover(string name, int energy, int cargoKg)
            : base(name, energy)
        {
            CargoKg = cargoKg;
        }

        public override int GetEnergyCost(int distance)
        {
            return 2 * distance + CargoKg;
        }
    }
}
