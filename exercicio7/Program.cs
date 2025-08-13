namespace Exercicio7;

internal class Program
{
    static void Main(string[] args)
    {
        string senhaCorreta = "aulaCsharp";
        string senhaDigitada = "exemplo";

        if (senhaCorreta == senhaDigitada)
                {
            Console.WriteLine($"Senha digitada: {senhaDigitada}");
            Console.WriteLine("Senha correta, acesso Liberado");

        }
        else
        {
            Console.WriteLine($"Senha digitada: {senhaDigitada}");
            Console.WriteLine("Senha incorreta, acesso Negado");
        }   
    }
}


