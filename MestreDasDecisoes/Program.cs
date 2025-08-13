namespace MestreDasDecisoes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- O Mestre das Decisões em Ação! ---");
            Console.WriteLine();

            Console.WriteLine("Decisão simples utilizando IF/ELSE");

            bool estaChovendo = true;
            bool fazSol = false;

            Console.WriteLine("Está chovendo? " + estaChovendo);
            Console.WriteLine($"Faz sol? {fazSol}");

            if (estaChovendo)
            {
                Console.WriteLine("Leve o guarda-chuva");
            }
            else
            {
                Console.WriteLine("Clima neutro, vista-se normalmente!");
            }


            Console.WriteLine();
            Console.WriteLine("Decisão com idade para entrar no clube");

            int idade = 17;
            bool temConvite = true;

            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Tem convite? {temConvite}");

            //verificar se idade é maior ou igual a 18 e se tem convite
            if (idade >= 18 && temConvite)
            {
                Console.WriteLine("Você pode entrar no clube!");
            }
            //verifique se tem convite mas idade é menor que 18
            else if (temConvite)
            {
                Console.WriteLine("Você pode entrar no clube, mas precisa de um responsável para entrar");
            }
            //se não tem idade E/OU nem convite
            else
            {
                Console.WriteLine("Você não pode entrar no clube!");
            }

            Console.WriteLine();
            Console.WriteLine("Decisões utilizando o SWITCH (escolha)");

            Console.WriteLine($"Avaliação de notas (A, B, C, D, E e F)");

            char nota = 'B';

            Console.WriteLine($"Nota: {nota}");

            switch (nota)
            {
                case 'A':
                    Console.WriteLine("parabéns, excelente desempenho!");
                    break;
                case 'B':
                    Console.WriteLine("Muito bom, continue assim!");
                    break;
                case 'C':
                    Console.WriteLine("Bom, mas pode melhorar!");
                    break;
                case 'D':
                    Console.WriteLine("Regular, é necessario se esforçar mais");
                    break;
                case 'E':
                    Console.WriteLine("Insuficiente, é preciso estudar mais!");
                    break;
                case 'F':
                    Console.WriteLine("Reprovado, é necessario refazer a prova!");
                    break;
                default:
                    Console.WriteLine("Nota inválida, tente novamente");
                    break;

            }
        }
    }
}

