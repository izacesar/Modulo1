namespace Exercicio11;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Carrinho de Compras");

        double totalCompra = 0.0;
        char continuarComprando = 's';

        while (continuarComprando == 's')
        {
            Console.WriteLine("Digite o preço do item: ");
            totalCompra = totalCompra + Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Deseja adicionar mais itens? (s/n)");
            continuarComprando = Convert.ToChar(Console.ReadLine());
        }
        Console.WriteLine($"O total da compra foi: {totalCompra:F2}");
    }
}



