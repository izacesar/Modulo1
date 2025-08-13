using System.ComponentModel.Design;

namespace exercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double notaDoAluno = 8.5;

            if (notaDoAluno >= 9.0)
            {
                Console.WriteLine($"A nota do aluno é : {notaDoAluno} ");
                Console.WriteLine("conceito A");
            }
            else if (notaDoAluno >= 8.0  && notaDoAluno < 9.0)
                    {
                Console.WriteLine($"A nota do aluno é: {notaDoAluno} ]");
                Console.WriteLine("conceito B");
            }
            else if (notaDoAluno >= 7.0 && notaDoAluno < 8.0)
            {
                Console.WriteLine($"A nota do aluno é: {notaDoAluno}");
                Console.WriteLine("conceito C ");
            }
            else if (notaDoAluno >= 6.0 && notaDoAluno < 7.0)
            {
                Console.WriteLine($"A nota do aluno é: {notaDoAluno}");
                Console.WriteLine("conceito D ");
            }
            else
            {
                Console.WriteLine($"A nota do aluno é: {notaDoAluno}");
                Console.WriteLine("conceito F ");
            }
        }
    }
}
