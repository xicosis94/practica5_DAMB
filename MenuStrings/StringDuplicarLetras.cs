using System;
using System.Text;


public class StringDuplicarLetras
{
    public string ejecutar(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return texto;

        StringBuilder resultado = new StringBuilder(texto.Length * 2);

        foreach (char c in texto)
        {
            resultado.Append(c, 2);
        }

        return resultado.ToString();
    }
}
