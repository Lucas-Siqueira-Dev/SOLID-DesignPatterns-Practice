namespace LSP_Practice
{
    public class PatoDeBorracha : IFloat, IQuack
    {
        public void Grasnar() => Console.WriteLine("Squeak! (Barulho de borracha apertada)");
        public void Boiar() => Console.WriteLine("Pato de borracha boiando na banheira.");
    }
}
