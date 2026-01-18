namespace LSP_Practice
{
    public class Pato : IFly, IFloat, IQuack
    {
        public void Grasnar() => Console.WriteLine("Quack! Quack! (Som natural)");
        public void Voar() => Console.WriteLine("Pato voando alto com as asas.");
        public void Boiar() => Console.WriteLine("Pato boiando na água de forma natural.");
    }
}
