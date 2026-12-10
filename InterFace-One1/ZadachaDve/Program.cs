namespace ZadachaDve
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDelivery bicycle = new BicycleDelivery();
            IDelivery car = new CarDelivery();
            bicycle.Deliver("ул. Роза 5");
            car.Deliver("ул. Липа 12");
        }
    }
}
