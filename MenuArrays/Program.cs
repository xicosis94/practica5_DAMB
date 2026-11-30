using System;

Console.WriteLine("Elige un programa:");
Console.WriteLine("1. Calcular Máximo");
Console.WriteLine("2. Calcular Minimo");
Console.WriteLine("3. Calcular Mediana");
Console.WriteLine("4. Calcular Media");
Console.WriteLine("5. Ordenar un Array de menor a mayor");
Console.WriteLine("6. Calcular la desviación típica de un array");
Console.WriteLine("7. Binarizar un array en base a un número n.");
Console.Write("Opción: ");

string? opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        new Maximo().Ejecutar();
        break;
    case "2":
        new CalcularMinimo().Ejecutar();
        break;
    case "3":
        new Array_mediana().Ejecutar();
        break;
    case "4":
        new Media().Ejecutar();
        break;
    case "5":
        new ordenarMenorMayor().Ejecutar();
        break;
    case "6":
        new ArrayOperations().Ejecutar();
        break;
    case "7":
        new CambioBinario().Ejecutar();
        break;
    default:
        Console.WriteLine("Opción no válida.");
        break;
}