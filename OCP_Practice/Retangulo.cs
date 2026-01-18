namespace OCP_Practice
{
    public class Retangulo : IShape
    {
        public double Largura { get; set; }
        public double Comprimento { get; set; }

        public  Retangulo (double largura, double comprimento)
        {
            Largura = largura;
            Comprimento = comprimento;
        }
        public double CalcularArea() => Largura * Comprimento;
    }
}
