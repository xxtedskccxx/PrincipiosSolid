namespace PrincipiosSolid
{
    public interface IDescuentoCliente
    {
        double CalcularDescuento(double precio);
    }

    public class ClienteRegular : IDescuentoCliente
    {
        public double CalcularDescuento(double precio) => precio * 0.05;
    }

    public class ClientePremium : IDescuentoCliente
    {
        public double CalcularDescuento(double precio) => precio * 0.1;
    }

    public class CalculadoraDeDescuentos
    {
        public double CalcularDescuento(double precio, IDescuentoCliente tipoCliente)
        {
            return tipoCliente.CalcularDescuento(precio);
        }
    }
}