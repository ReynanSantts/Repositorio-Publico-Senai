using System;

class Program
{
    public static void Main(string[] args)
    {
        // Algoritimo de dizer qual numero é maior

        int [] numeros = new int[2];

        for (int count = 0; count <3; count++)
        {
            Console.WriteLine($"Verificação {count+1}");
            Console.WriteLine("Digite o primeiro numero: ");
            numeros[0] = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo numero: ");
            numeros[1] = int.Parse(Console.ReadLine());



            if (numeros[0] > numeros[1])
            {
                Console.WriteLine($"O numero {numeros[0]} é maior que {numeros[1]}");
            }
            else if (numeros[1] > numeros[0]) {
                Console.WriteLine($"O numero {numeros[1]} é maior que o {numeros[0]}");
            }
            else
            {
                Console.WriteLine("Os numeros digitados são iguais");
            }
        }
    }
}