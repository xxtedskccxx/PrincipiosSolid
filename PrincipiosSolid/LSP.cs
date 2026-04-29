using System;

namespace PrincipiosSolid
{
    public abstract class Vehiculo
    {
        public virtual void Conducir()
        {
            // Lógica de conducción general
        }
    }

    public interface IVehiculoConMaletero
    {
        void AbrirMaletero();
    }

    public class Bicicleta : Vehiculo
    {
        public override void Conducir()
        {
            Console.WriteLine("Conducir bicicleta");
        }
    }

    public class Coche : Vehiculo, IVehiculoConMaletero
    {
        public override void Conducir()
        {
            Console.WriteLine("Conducir coche");
        }

        public void AbrirMaletero()
        {
            Console.WriteLine("Lógica para abrir maletero");
        }
    }
}