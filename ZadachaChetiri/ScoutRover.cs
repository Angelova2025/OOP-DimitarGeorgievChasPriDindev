using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ZadachaChetiri
{
    internal class ScoutRover : Rover
    {
        public bool CameraOn { get; set; }

        public ScoutRover(string name, int energy, bool cameraOn)
            : base(name, energy)
        {
            CameraOn = cameraOn;
        }

        public override int GetEnergyCost(int distance)
        {
            return distance + (CameraOn ? 5 : 0);
        }
    }
}

