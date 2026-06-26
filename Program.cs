﻿using System;

class Program
{
    public static void Main(string[] args)
    {
        // Algoritimo de dizer se é maior de idade

        for (int count = 0; count < 10; count++)
        {
            Console.WriteLine($"Verificação {count+1}");
            Console.WriteLine("Digite a sua idade");
            int idade = int.Parse(Console.ReadLine());

            if (idade >= 18)
            {
                Console.WriteLine("Voce é maior de idade");
            }
            else
            {
                Console.WriteLine("Voce é menor de idade");
            }
        
    }
}
}
