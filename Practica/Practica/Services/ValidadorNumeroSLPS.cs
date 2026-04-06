namespace Practica.Services;

public class ValidadorNumeroSLPS
{
    public bool EsValidoSLPS(string numeroSLPS)
    {
        if (string.IsNullOrWhiteSpace(numeroSLPS))
        {
            return false;
        }

        foreach (char caracterSLPS in numeroSLPS)
        {
            if (caracterSLPS < '0' || caracterSLPS > '9')
            {
                return false;
            }
        }

        return true;
    }
}