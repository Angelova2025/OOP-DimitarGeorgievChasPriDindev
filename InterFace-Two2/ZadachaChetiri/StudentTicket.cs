using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaChetiri
{
    internal class StudentTicket : ITicket
    {
        public int CalculatePrice(int count)
        {
            return count * 8;
        }
    }
}
