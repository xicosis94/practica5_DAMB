using System;

class NumeroPell
{
    public void ejecutar()
    {
        int numero = 0;
        int anterior = 1;
        int siguiente;

        Console.WriteLine(numero);
        Console.WriteLine(anterior);

        for (int i = 2; i < 15; i++)
        {
            siguiente = 2 * anterior + numero;

            Console.WriteLine(siguiente);

            numero = anterior;
            anterior = siguiente;
        }
    }
}