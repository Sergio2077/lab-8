using System;

class DibujarFigura
{
    static void Main()
    {
        Console.Write("Ingrese un número N: ");
        int N = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Figura:");

        for (int i = 1; i <= N; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(j);
            }
            Console.WriteLine(); // Salto de línea después de cada fila
        }
    }
}
// no ponga 100, ni yo se que paso ahi