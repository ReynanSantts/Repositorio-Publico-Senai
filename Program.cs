﻿using System;

class Program
{
    public static void Main(string[] args)
    {
        // Algoritimo DE dizer se é par ou impar

        for(int count = 0; count < 5; count++)
        {
            Console.WriteLine("Digite um numero");
            int numero = int.Parse(Console.ReadLine());

            if(numero %2 == 0)
            {
                Console.WriteLine($"O numero {numero} é par");
            }
            else
            {
                Console.WriteLine($"O numero {numero} é impar");
            }
        }

       

    }
}