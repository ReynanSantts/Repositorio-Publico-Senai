using System;

class Program
{
    public static void Main(string[] args)
    {
        // Algoritimo de media

        float[] notas = new float[3];
        float media;


        for (int count = 0; count < notas.Length; count++)
        {
            Console.WriteLine($"Verificação {count + 1}");
            Console.WriteLine($"Digite o nome do aluno {count + 1}");
            string nomeAluno = Console.ReadLine();

            Console.WriteLine("Digite a primeira nota do aluno");
            notas[0] = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite a segunda nota do aluno");
            notas[1] = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite a terceira nota do aluno");
            notas[2] = float.Parse(Console.ReadLine());

            media = (notas[0] + notas[1] + notas[2]) / 3;

            if (media > 7)
            {
                Console.WriteLine($"O aluno {nomeAluno} foi aprovado com a média {media:0.00}");
            }
            else if (media >= 5 && media <= 6.9)
            {
                Console.WriteLine($"O Aluno {nomeAluno} está em recuperação com a média {media:0.00}");
            }
            else
            {
                Console.WriteLine($"O aluno {nomeAluno} foi reprovado com a média {media:0.00}");
            }
        }


    }
}