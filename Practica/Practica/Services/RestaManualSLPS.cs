using Practica.Interfaces;

namespace Practica.Services;

public class RestaManualSLPS : IOperacionSLPS
{
    public string CalcularSLPS(string numeroASLPS, string numeroBSLPS)
    {
        if (SonIgualesSLPS(numeroASLPS, numeroBSLPS))
        {
            return "0";
        }

        bool esNegativoSLPS = false;

        if (EsMenorSLPS(numeroASLPS, numeroBSLPS))
        {
            string auxiliarSLPS = numeroASLPS;
            numeroASLPS = numeroBSLPS;
            numeroBSLPS = auxiliarSLPS;
            esNegativoSLPS = true;
        }

        string resultadoSLPS = "";
        int prestamoSLPS = 0;

        int iSLPS = numeroASLPS.Length - 1;
        int jSLPS = numeroBSLPS.Length - 1;

        while (iSLPS >= 0)
        {
            int digitoASLPS = (numeroASLPS[iSLPS] - '0') - prestamoSLPS;
            int digitoBSLPS = 0;

            if (jSLPS >= 0)
            {
                digitoBSLPS = numeroBSLPS[jSLPS] - '0';
            }

            if (digitoASLPS < digitoBSLPS)
            {
                digitoASLPS = digitoASLPS + 10;
                prestamoSLPS = 1;
            }
            else
            {
                prestamoSLPS = 0;
            }

            int restaSLPS = digitoASLPS - digitoBSLPS;
            resultadoSLPS = restaSLPS.ToString() + resultadoSLPS;

            iSLPS--;
            jSLPS--;
        }

        resultadoSLPS = QuitarCerosIzquierdaSLPS(resultadoSLPS);

        if (esNegativoSLPS)
        {
            return "-" + resultadoSLPS;
        }

        return resultadoSLPS;
    }

    private bool SonIgualesSLPS(string numeroASLPS, string numeroBSLPS)
    {
        numeroASLPS = QuitarCerosIzquierdaSLPS(numeroASLPS);
        numeroBSLPS = QuitarCerosIzquierdaSLPS(numeroBSLPS);

        return numeroASLPS == numeroBSLPS;
    }

    private bool EsMenorSLPS(string numeroASLPS, string numeroBSLPS)
    {
        numeroASLPS = QuitarCerosIzquierdaSLPS(numeroASLPS);
        numeroBSLPS = QuitarCerosIzquierdaSLPS(numeroBSLPS);

        if (numeroASLPS.Length < numeroBSLPS.Length)
        {
            return true;
        }

        if (numeroASLPS.Length > numeroBSLPS.Length)
        {
            return false;
        }

        for (int iSLPS = 0; iSLPS < numeroASLPS.Length; iSLPS++)
        {
            if (numeroASLPS[iSLPS] < numeroBSLPS[iSLPS])
            {
                return true;
            }

            if (numeroASLPS[iSLPS] > numeroBSLPS[iSLPS])
            {
                return false;
            }
        }

        return false;
    }

    private string QuitarCerosIzquierdaSLPS(string numeroSLPS)
    {
        int indiceSLPS = 0;

        while (indiceSLPS < numeroSLPS.Length - 1 && numeroSLPS[indiceSLPS] == '0')
        {
            indiceSLPS++;
        }

        return numeroSLPS.Substring(indiceSLPS);
    }
}