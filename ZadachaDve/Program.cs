namespace ZadachaDve
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentTicket student = new StudentTicket("Deadpool: The film", 12, "СУ Йордан Йовков");
            student.PrintTicket();
            student.PrintStudentTicket();
        }
    }
}
