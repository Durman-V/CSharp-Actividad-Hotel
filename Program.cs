using System;
using System.Collections.Generic;

class HotelWC
{
    static void Main(string[] args)
    {
        List<double> facturas = new List<double>();

        string continuar = "S";

        while (continuar.ToUpper() == "S")
        {
            Console.WriteLine("===== HOTEL WC =====");

            Console.Write("Ingrese cantidad de huéspedes: ");
            int huespedes = int.Parse(Console.ReadLine());

            Console.Write("Ingrese cantidad de días de estadía: ");
            int dias = int.Parse(Console.ReadLine());

            double tarifa = 0;
            double descuento = 0;

            if (huespedes == 1)
            {
                tarifa = 2500;
                descuento = 0.05;
            }
            else if (huespedes == 2)
            {
                tarifa = 4600;
                descuento = 0.09;
            }
            else if (huespedes >= 3)
            {
                tarifa = 5200;
                descuento = 0.15;
            }

            double subtotal = dias * tarifa;
            double iva = subtotal * 0.19;
            double totalConIva = subtotal + iva;
            double valorDescuento = totalConIva * descuento;
            double totalPagar = totalConIva - valorDescuento;

            facturas.Add(totalPagar);

            Console.WriteLine("\n----- FACTURA -----");
            Console.WriteLine("Subtotal: $" + subtotal);
            Console.WriteLine("IVA (19%): $" + iva);
            Console.WriteLine("Total con IVA: $" + totalConIva);
            Console.WriteLine("Descuento aplicado: $" + valorDescuento);
            Console.WriteLine("TOTAL A PAGAR: $" + totalPagar);
            Console.WriteLine("-------------------\n");

            Console.Write("¿Desea registrar otra factura? (S/N): ");
            continuar = Console.ReadLine();
            Console.WriteLine();
        }

        Console.WriteLine("===== RESUMEN DE FACTURAS =====");
        for (int i = 0; i < facturas.Count; i++)
        {
            Console.WriteLine("Factura " + (i + 1) + ": $" + facturas[i]);
        }

        Console.WriteLine("Gracias por usar el sistema.");
    }
}
