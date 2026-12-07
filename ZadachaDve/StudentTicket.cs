using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadachaDve
{
    internal class StudentTicket : Ticket
    {
        private string schoolName;
        public string SchoolName
        {
            get { return schoolName; }
            set { schoolName = value; }
        }
        public StudentTicket(string showName, decimal price, string schoolName) : base(showName, price)
        {
            this.schoolName = schoolName;
        }
        public void PrintStudentTicket()
        {
            PrintTicket();
            Console.WriteLine($"Училище: {schoolName}");
        }
    }
}
