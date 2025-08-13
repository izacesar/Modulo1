namespace Exercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int curto = 1;
            int medio = 2;
            int longo = 3;


            char trajeto = '2';

            Console.WriteLine($"Trajeto escolhido: {trajeto} (Médio)");

            switch (trajeto)
            {
                case '1':
                    Console.WriteLine("Sugestão: Vá a pé ou de bicicleta.");
                    break;
                case '2':
                    Console.WriteLine("Sugestão: Use transporte público ou carro.");
                    break;
                case '3':
                    Console.WriteLine("Sugestão: Considere avião ou ônibus de viagem.");
                    break;
                default:
                    Console.WriteLine("Tipo de trajeto inválido. Por favor, escolha 1, 2 ou 3.");
                    break;


            }
        }

    }

}
