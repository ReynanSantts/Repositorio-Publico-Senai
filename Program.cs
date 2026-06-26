using System;

class Program
{
    public static void Main(string[] args)
    {
        // Algoritimo de dizer qual numero é maior

        for (int count = 0; count < 10; count++)
        {
            Console.WriteLine($"Verificação {count+1}");
            Console.WriteLine("Digite o 1° numero");
            int numero1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o 2° numero");
            int numero2 = int.Parse(Console.ReadLine());

            if (numero1 > numero2)
            {
                Console.WriteLine($"O numero {numero1} é maior que {numero2}");
            }
            else if (numero2 > numero1) {
                Console.WriteLine($"O numero {numero2} é maior que o {numero1}");
            }
            else
            {
                Console.WriteLine("Os numeros digitados são iguais");
            }
        }
    }
}