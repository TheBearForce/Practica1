using Practica.Interfaces;

namespace Practica.Services;

public class SumaManualSLPS : IOperacionSLPS
{
    public string CalcularSLPS(string numeroASLPS, string numeroBSLPS)
    {
        string resultadoSLPS = "";
        int acarreoSLPS = 0;

        int iSLPS = numeroASLPS.Length - 1;
        int jSLPS = numeroBSLPS.Length - 1;

        while (iSLPS >= 0 || jSLPS >= 0 || acarreoSLPS > 0)
        {
            int digitoASLPS = 0;
            int digitoBSLPS = 0;

            if (iSLPS >= 0)
            {
                digitoASLPS = numeroASLPS[iSLPS] - '0';
            }

            if (jSLPS >= 0)
            {
                digitoBSLPS = numeroBSLPS[jSLPS] - '0';
            }

            int sumaSLPS = digitoASLPS + digitoBSLPS + acarreoSLPS;
            int digitoResultadoSLPS = sumaSLPS % 10;
            acarreoSLPS = sumaSLPS / 10;

            resultadoSLPS = digitoResultadoSLPS.ToString() + resultadoSLPS;

            iSLPS--;
            jSLPS--;
        }

        return resultadoSLPS;
    }
}