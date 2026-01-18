using OCP_Practice;

class Program
{
    static void Main(string[] args)
    {
        // 1. Instanciamos a nossa ferramenta (a classe de alto nível)
        // Note que ela não recebe nada no construtor desta vez, 
        // pois a "dependência" entra direto no método.
        ICalculadoraArea calc = new ConsoleCalculadora();
        List<IShape> formas = new List<IShape>()
        {
            new Circulo(5.0),
            new Retangulo(10.0, 20.0)
        };

        // 3. Chamamos o método da calculadora. 
        // Veja a mágica: o mesmo método aceita objetos totalmente diferentes!
        Console.WriteLine("--- Calculando Áreas ---");

        foreach (var forma in formas)
        {
            calc.ExibirArea(forma);
        }

        // 4. Se amanhã você criar um Triangulo, bastaria fazer:
        // var meuTri = new Triangulo(10, 5);
        // calculadora.ExibirArea(meuTri);
    }
}