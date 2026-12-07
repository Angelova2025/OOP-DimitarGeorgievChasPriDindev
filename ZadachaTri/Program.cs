namespace ZadachaTri
{
    internal class Program
    {
        static void Main(string[] args)
        {
             Character character = new Character("Димитър Андонов");
             character.Speak();
             Dragon dragon = new Dragon("Георги");
             dragon.Speak();
             Wizard wizard = new Wizard("Патрик");
             wizard.Speak();
        }
    }
}
