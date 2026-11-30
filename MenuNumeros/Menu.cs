public class Menu
{
    private DatosMenu datosMenu = new DatosMenu();
    private int opcionSeleccionada;
    public void MostrarMenu()
    {
        do
        {
            string[] opciones = datosMenu.getMenuOpciones();
            Console.WriteLine("----------------------------------");
            foreach (string opcion in opciones)
            {
                Console.WriteLine(opcion);
            }
            Console.WriteLine("----------------------------------");
            if(!int.TryParse(Console.ReadLine(), out opcionSeleccionada))
            {
                Console.WriteLine("Error: Introduzca un número válido.");
                MostrarMenu();
            }
            else
            {
                switch (opcionSeleccionada)
                {
                    
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    case 1:
                        new CalcularPrimo().ejecutar();
                        break;
                    case 2:
                        new CalcularFactorial().ejecutar();
                        break;
                    case 3:
                        new DevolverHora().ejecutar();
                        break;
                    case 4:
                        new NumeroPell().ejecutar();
                        break;
                    case 5:
                        Console.WriteLine("Ingrese un número para verificar si es un número de Armstrong:");
                        if(int.TryParse(Console.ReadLine(), out int numero))
                        {
                            new NumeroArmstrong().ejecutar(numero);
                        }
                        else
                        {
                            Console.WriteLine("Error: Introduzca un número válido.");
                            MostrarMenu();
                            break;
                        }
                        break;
                    case 6:
                        Console.WriteLine("Ingrese un número para comprobar que sus dígitos sean diferentes entre sí: ");
                        if(int.TryParse(Console.ReadLine(), out int numeroDiferente))
                        {
                            new NumeroDigitosDiferentes().ejecutar(numeroDiferente);
                        }
                        else
                        {
                            Console.WriteLine("Error: Introduzca un número válido.");
                            MostrarMenu();
                            break;
                        }
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione una opción del menú.");
                        break;
                }
            }
        }while(opcionSeleccionada != 0);
    }
}