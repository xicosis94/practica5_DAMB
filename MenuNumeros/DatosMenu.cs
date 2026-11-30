public class DatosMenu
{
    private readonly string[] MenuOpciones =
    {
        "1. Redondear el número al alza.",
        "2. Eliminar los decimales del número.",
        "3. Dados tres coeficientes ejecutar la ecuación de segundo grado.",
        "0. Salir."
    };

    public string[] getMenuOpciones()
    {
        return MenuOpciones;
    }
}