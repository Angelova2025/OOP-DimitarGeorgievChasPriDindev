namespace ZadachaChetiri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Rover> rovers = new List<Rover>()
            {
                new CargoRover("Атлас", 40, 12),
                new ScoutRover("Искра", 15, true),
                new CargoRover("Болт", 18, 3)
            };

            foreach (Rover rover in rovers)
            {
                rover.Travel(10);
            }
        }
    }
}
