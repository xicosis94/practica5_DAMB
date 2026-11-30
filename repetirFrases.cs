using System;

class Repetition
{
    static void StringRepeticion()
    {
        Console.WriteLine("Introduce el primer texto:");
        string texto1 = Console.ReadLine();

        Console.WriteLine("Introduce el segundo texto:");
        string texto2 = Console.ReadLine();

        Console.WriteLine("¿Cuántas veces quieres repetirlos?");
        int numero = Convert.ToInt32(Console.ReadLine());

        string resultado = "";

        for (int i = 0; i < numero; i++)
        {
            resultado += texto1 + " " + texto2 + " ";
        }

        Console.WriteLine(resultado.Trim());
    }
}