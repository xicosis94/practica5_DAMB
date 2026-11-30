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
                        new RedondearAlza().alza();
                        break;
                    case 2:
                        new eliminarDecimales().eliminarDec();
                        break;
                    case 3:
                        new Ecuacion_segundoGrado().Ejecutar();
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione una opción del menú.");
                        break;
                }
            }
        }while(opcionSeleccionada != 0);
    }
}