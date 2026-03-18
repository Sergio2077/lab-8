using System;

class Tienda
{
    static void Main()
    {
        double totalVentas = 0;
        int clientesAtendidos = 0;
        int opcion;

        do
        {
            Console.WriteLine("/////MENÚ PRINCIPAL/////");
            Console.WriteLine("1) Registrar compra");
            Console.WriteLine("2) Mostrar total de ventas");
            Console.WriteLine("3) Mostrar cantidad de clientes atendidos");
            Console.WriteLine("4) Salir");
            Console.Write("Seleccione una opción: ");
            
            // Leemos la opción como string y la convertimos a entero
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    // Registrar compra
                    Console.Write("Ingrese el monto de la compra: ");
                    double monto = Convert.ToDouble(Console.ReadLine());
                    totalVentas += monto;
                    clientesAtendidos++;
                    Console.WriteLine("Compra registrada correctamente.");
                    break;

                case 2:
                    // Mostrar total de ventas
                    Console.WriteLine($"Total de ventas del día: {totalVentas:C2}");
                    break;

                case 3:
                    // Mostrar cantidad de clientes
                    Console.WriteLine($"Clientes atendidos: {clientesAtendidos}");
                    break;

                case 4:
                    Console.WriteLine("Saliste del programa");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        } while (opcion != 4);
    }
}
