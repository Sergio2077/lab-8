using System;

class ContadorParesImpares
{
    static void Main()
    {
        // Solicitar al usuario un número entero
        Console.Write("Ingrese un número entero positivo: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        // Inicializar variables
        int suma = 0;
        int pares = 0;
        int impares = 0;

        // Recorrer desde 1 hasta el número ingresado
        for (int i = 1; i <= numero; i++)
        {
            suma += i; // Acumular suma

            // Verificar si el número es par o impar
            if (i % 2 == 0)
                pares++;
            else
                impares++;
        }

        // Mostrar resultados
        Console.WriteLine($"\nResultados para el rango de 1 a {numero}:");
        Console.WriteLine($"Suma total: {suma}");
        Console.WriteLine($"Cantidad de números pares: {pares}");
        Console.WriteLine($"Cantidad de números impares: {impares}");
    }
}