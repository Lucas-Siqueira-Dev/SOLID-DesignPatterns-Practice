namespace OCP_Practice
{
    public class ConsoleCalculadora : ICalculadoraArea
    {
        public void ExibirArea(IShape forma)
        {
            Console.WriteLine($"A área desta forma é: {forma.CalcularArea():F2}");
        }
    }
}
