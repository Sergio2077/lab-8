double nota;
double sumaNotas = 0;
double promedio;
int aprobados = 0;
int reprobados = 0;

Console.WriteLine("Ingrese la nota");
Console.WriteLine("recuerde que la nota minima es de 61");
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Ingrese la nota del estudiante {0}", i);
    nota = Convert.ToDouble(Console.ReadLine());
    sumaNotas += nota;
    if (nota >= 61)
    {
        aprobados++;
    }
    else
    {
        reprobados++;
    }
}
promedio = sumaNotas / 10;
Console.WriteLine($"Promedio de la clase: {promedio:F2}");
Console.WriteLine($"Cantidad de aprobados: {aprobados}");
Console.WriteLine($"Cantidad de reprobados: {reprobados}");