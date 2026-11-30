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
                        new calcularPrimo().Ejecutar();
                        break;
                    case 2:
                        new CalcularFactorial().Ejecutar();
                        break;
                    case 3:
                        new devolverHora().Ejecutar();
                        break;
                    case 4:
                        new numeroPell().Ejecutar();
                        break;
                    case 5:
                        Console.WriteLine("Ingrese un número para verificar si es un número de Armstrong:");
                        if(int.TryParse(Console.ReadLine(), out int numero))
                        {
                            new NumeroArmstrong().Ejecutar(numero);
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
                            new NumeroOperations().Ejecutar(numeroDiferente);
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