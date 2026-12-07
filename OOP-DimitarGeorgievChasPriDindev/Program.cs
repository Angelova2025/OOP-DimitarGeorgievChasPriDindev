namespace OOP_DimitarGeorgievChasPriDindev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RobotLibrariran robotLibrariran = new RobotLibrariran("Робот Либрариран", "Малкият принц");
            robotLibrariran.Introduce();
            robotLibrariran.TitleOfBook();
            DeliveryRobot deliveryRobot = new DeliveryRobot("Робот Доставчик", 5);
            deliveryRobot.Introduce();
            deliveryRobot.Deliver();
        }
    }
}
