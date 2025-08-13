namespace Exercicio14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("exercicio14");

            Console.WriteLine($"A soma das media é {CalcularMedia(7.5, 8.0, 6.0)}");
        }

        public static double CalcularMedia(double nota1, double nota2, double nota3)
        {
            double soma = nota1 + nota2 + nota3;
            double media = soma / 3;

            return media;
        }

    }
}




