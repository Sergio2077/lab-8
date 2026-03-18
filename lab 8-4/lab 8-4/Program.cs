using System;

class ContarNumeros
{
    static void Main()
    {
        int numero;
        int totalNumeros = 0;
        int positivos = 0;
        int negativos = 0;
        int suma = 0;

        Console.WriteLine("Ingrese números (0 para terminar):");

        do
        {
            Console.Write("Número: ");
            numero = Convert.ToInt32(Console.ReadLine());

            if (numero != 0)
            {
                totalNumeros++;
                suma += numero;

                if (numero > 0)
                    positivos++;
                else
                    negativos++;
            }

        } while (numero != 0);

        Console.WriteLine("\n--- RESULTADOS ---");
        Console.WriteLine($"Cantidad de números ingresados (sin contar el 0): {totalNumeros}");
        Console.WriteLine($"Números positivos: {positivos}");
        Console.WriteLine($"Números negativos: {negativos}");
        Console.WriteLine($"Suma total: {suma}");
    }
}