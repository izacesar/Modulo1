namespace Exercicio15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrecoPromocional(55, 50);
            PrecoPromocional(45, 50);

        }

        public static bool PrecoPromocional(double PrecoProduto, double precoMaximo)
        {
            if (PrecoProduto >= precoMaximo)
            {
                Console.WriteLine($"Verificando produto 1 R$ {PrecoProduto} com máximo R$ {precoMaximo}:");
                Console.WriteLine("O produto não está na promoção");
                return false;
            }
            else
            {
                Console.WriteLine($"Verificando produto 2 R$ {PrecoProduto} com máximo R$ {precoMaximo}:");
                Console.WriteLine("O produto está na promoção");
                return true;
            }
        }
    }
}