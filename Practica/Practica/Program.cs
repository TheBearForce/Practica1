using Practica.Interfaces;
using Practica.Services;

namespace Practica;

internal class Program
{
    static void Main(string[] args)
    {
        ValidadorNumeroSLPS validadorSLPS = new ValidadorNumeroSLPS();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== CALCULADORA DE NUMEROS GRANDES ===");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opcion: ");

            string opcionSLPS = Console.ReadLine() ?? "";

            // 👉 OPCION SALIR
            if (opcionSLPS == "0")
            {
                Console.WriteLine("Saliendo del programa...");
                break;
            }

            // 👉 VALIDAR OPCION
            if (opcionSLPS != "1" && opcionSLPS != "2")
            {
                Console.WriteLine("Opcion invalida.");
                continue;
            }

            // 👉 PEDIR DATOS
            Console.Write("Ingrese numero A: ");
            string numeroASLPS = Console.ReadLine() ?? "";

            Console.Write("Ingrese numero B: ");
            string numeroBSLPS = Console.ReadLine() ?? "";

            // 👉 VALIDAR NUMEROS
            if (!validadorSLPS.EsValidoSLPS(numeroASLPS) ||
                !validadorSLPS.EsValidoSLPS(numeroBSLPS))
            {
                Console.WriteLine("Error: solo se permiten numeros enteros positivos.");
                continue;
            }

            // 👉 SELECCIONAR OPERACION
            IOperacionSLPS operacionSLPS;

            if (opcionSLPS == "1")
            {
                operacionSLPS = new SumaManualSLPS();
            }
            else
            {
                operacionSLPS = new RestaManualSLPS();
            }

            // 👉 EJECUTAR
            string resultadoSLPS = operacionSLPS.CalcularSLPS(numeroASLPS, numeroBSLPS);

            Console.WriteLine("Resultado: " + resultadoSLPS);
        }
    }
}