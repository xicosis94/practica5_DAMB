public class DatosMenu
{
    private readonly string[] MenuOpciones =
    {
        "1. Devolver si el string es un palíndromo.",
        "2. Escribir el nombre todo en mayúsculas y todo en minúsculas.",
        "3. Devolver el número de ocurrencias de una letra.",
        "4. Dados dos String distintos, hacer que se repitan las veces que informe el usuario.",
        "5. Dado un String, repetir cada ocurrencia de su letra. (NBA -> NNBBAA)",
        "6. Dado dos String, borrar del primero las ocurrencias del segundo.",
        "   (Real Zaragoza es de la realeza + Real = Zaragoza es de la eza)",
        "0. Salir."
    };

    public string[] getMenuOpciones()
    {
        return MenuOpciones;
    }
}