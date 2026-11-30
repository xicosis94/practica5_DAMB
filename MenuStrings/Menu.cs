using Practica_V;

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
                        new Palindromo().Ejecutar();
                        break;
                    case 2:
                        new MayusculasMinusculas().Ejecutar();
                        break;
                    case 3:
                        new Devolver_ocurrencias().Ejecutar();
                        break;
                    case 4:
                        new Repetition().Ejecutar();
                        break;
                    case 5:
                    //falta escribir código para que funcione
                        String texto;
                        Console.WriteLine("Introduzca el texto que quiere transformar:");
                        texto=Console.ReadLine();
                        new TransformadorTexto().Ejercicio(texto);
                        break;
                    case 6:
                    //falta escribir código para que funcione
                        //new StringOperations().Ejecutar();
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione una opción del menú.");
                        break;
                }
            }
        }while(opcionSeleccionada != 0);
    }
}