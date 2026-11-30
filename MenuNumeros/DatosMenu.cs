public class DatosMenu
{
    private readonly string[] MenuOpciones =
    {
        "1. Calcular si el numero es primo.",
        "2. Clacular el factorial de un numero introducido.",
        "3. Dado un número en segundos, devolver horas y minutos.",
        "4. Devolver los primeros 15 números de la serie de Pell.",
        "5. Devolver si un número es un número de Armstrong o no.",
        "6. Devolver si un número tiene todos sus dígidos diferentes.",
        "0. Salir."
    };

    public string[] getMenuOpciones()
    {
        return MenuOpciones;
    }
}