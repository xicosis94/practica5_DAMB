using System.Diagnostics;

string raiz = BuscarRaiz();
string? opcion;

do
{
    Console.WriteLine("======== MENÚ PRINCIPAL ========");
    Console.WriteLine("1. Arrays");
    Console.WriteLine("2. Decimales");
    Console.WriteLine("3. Números");
    Console.WriteLine("4. Strings");
    Console.WriteLine("0. Salir");
    Console.Write("Opción: ");
    opcion = Console.ReadLine()?.Trim();

    switch (opcion)
    {
        case "1": Lanzar("MenuArrays"); break;
        case "2": Lanzar("MenuDecimal"); break;
        case "3": Lanzar("MenuNumeros"); break;
        case "4": Lanzar("MenuStrings"); break;
        case "0":
        case null: Console.WriteLine("Hasta luego."); break;
        default: Console.WriteLine("Opción no válida."); break;
    }
} while (opcion != "0" && opcion != null);

// Abre otro proyecto y espera a que termine antes de volver al menú
void Lanzar(string proyecto)
{
    var info = new ProcessStartInfo("dotnet");
    info.ArgumentList.Add("run");
    info.ArgumentList.Add("--project");
    info.ArgumentList.Add(Path.Combine(raiz, proyecto));

    using var proceso = Process.Start(info)!;
    proceso.WaitForExit();
}

// Sube carpetas desde el ejecutable hasta encontrar la raíz del repositorio
string BuscarRaiz()
{
    var carpeta = new DirectoryInfo(AppContext.BaseDirectory);
    while (carpeta != null && !Directory.Exists(Path.Combine(carpeta.FullName, "MenuArrays")))
        carpeta = carpeta.Parent;

    return carpeta?.FullName
        ?? throw new DirectoryNotFoundException("No se encuentra la carpeta MenuArrays.");
}