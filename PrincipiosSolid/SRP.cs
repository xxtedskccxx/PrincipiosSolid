using System;

namespace PrincipiosSolid
{
    public class Pedido
    {
        public void CrearPedido(string cliente, string producto)
        {
            Console.WriteLine($"Pedido creado para el cliente {cliente} con el producto {producto}.");
        }
    }

    public class ServicioDeEnvio
    {
        public void EnviarPedido(string cliente, string direccion)
        {
            Console.WriteLine($"Pedido enviado a la dirección {direccion} para el cliente {cliente}.");
        }
    }

    public class ServicioDeFacturacion
    {
        public void ImprimirFactura(string cliente, string producto)
        {
            Console.WriteLine($"Factura impresa para el cliente {cliente} con el producto {producto}.");
        }
    }
}