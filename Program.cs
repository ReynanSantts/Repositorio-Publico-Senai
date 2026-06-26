using System;

class Program
{
    public static void Main(string[] args)
    {
        // Algoritimo de media

        for (int count = 0; count < 1; count++)
        {
            float media;
            float nota1;
            float nota2;
            float nota3;

            Console.WriteLine($"Verificação {count + 1}");
            Console.WriteLine($"Digite o nome do aluno {count + 1}");
            string nomeAluno = Console.ReadLine();
            Console.WriteLine("Digite a 1° nota");
            nota1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Digite a 2° nota");
            nota2 = float.Parse(Console.ReadLine());
            Console.WriteLine("Digite a 3° nota");
            nota3 = float.Parse(Console.ReadLine());

            media = (nota1 + nota2 + nota3) / 3;

            if (media > 7)
            {
                Console.WriteLine("O aluno foi aprovado");
            }
            else if (media >= 5 && media <= 6.9)
            {
                Console.WriteLine("O Aluno está em recuperação");
            }
            else
            {
                Console.WriteLine("O aluno foi reprovado");
            }
        }


    }
}