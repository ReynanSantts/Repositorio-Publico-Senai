﻿using System;

class Program
{
    public static void Main(string[] args)
    {
        // Algoritimo de tabuada
        Console.WriteLine("Digite um numero para calcular a tabuada");
        int numero = int.Parse(Console.ReadLine());

        for( int count = 1; count <=10; count++)
        {
            
            Console.WriteLine($"O resultado de {numero} x {count} é = {numero*count}");

        }
    }
}