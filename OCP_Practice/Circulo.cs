namespace OCP_Practice
{
    public class Circulo : IShape
    {
        public double Raio { get; set; }
        public Circulo(double raio) 
        {
            Raio = raio;
        }

        public double CalcularArea() => Math.PI * Math.Pow(Raio, 2);
    }
}
