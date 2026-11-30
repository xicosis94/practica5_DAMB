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
                        new Palindromo().ejecutar();
                        break;
                    case 2:
                        new MayusculasMinusculas().ejecutar();
                        break;
                    case 3:
                        new DevolverOcurrencias().ejecutar();
                        break;
                    case 4:
                        new RepetirFrases().ejecutar();
                        break;
                    case 5:
                        String texto;
                        Console.WriteLine("Introduzca el texto que quiere modificar: ");
                        texto=Console.ReadLine();
                        string resultado1= new StringDuplicarLetras().ejecutar(texto);
                        Console.WriteLine(resultado1);
                        break;
                    case 6:
                        String frase,eliminacion;
                        Console.WriteLine("Introduzca el texto que quiere transformar: ");
                        frase=Console.ReadLine();
                        Console.WriteLine("Ingrese lo que quiere eliminar del texto introducido anteriormente: ");
                        eliminacion=Console.ReadLine();
                        string resultado2 = new BorrarApariciones().ejecutar(frase,eliminacion);
                        Console.WriteLine(resultado2);
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione una opción del menú.");
                        break;
                }
            }
        }while(opcionSeleccionada != 0);
    }
}