using LSP_Practice;

class Program
{
    static void Main(string[] args)
    {
        static void RealizarShowDeSons(IQuack animal)
        {
            animal.Grasnar();
        }

        // Esse método SÓ ACEITA quem realmente voa.
        static void IniciarVoo(IFly voador)
        {
            voador.Voar();
        }

        List<IQuack> barulhentos = new List<IQuack>
        {
            new Pato(),
            new PatoDeBorracha(),
        };

        foreach (var b in barulhentos)
        {
            RealizarShowDeSons(b);
        }

        var patinhoReal = new Pato();
        var patinhoBorracha = new PatoDeBorracha();

        // 1. Ambos grasnam (LSP respeitado para IQuack)
        RealizarShowDeSons(patinhoReal);
        RealizarShowDeSons(patinhoBorracha);

        // 2. Só o real voa
        IniciarVoo(patinhoReal);

        // 3. DESAFIO: Tente descomentar a linha abaixo. 
        // O Visual Studio vai dar erro e nem vai deixar você rodar!
        //IniciarVoo(patinhoBorracha);
    }
}