using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaTri
{
    internal class Coin : IReward
    {
        public int GetPoints()
        {
            return 5; 
        }
    }
}
