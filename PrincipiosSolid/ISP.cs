namespace PrincipiosSolid
{
    public interface ITrabajador
    {
        void Trabajar();
    }

    public interface IDescansador
    {
        void Descansar();
    }

    public interface IComedor
    {
        void Comer();
    }

    public class Programador : ITrabajador, IDescansador, IComedor
    {
        public void Trabajar() { /* Escribiendo código... */ }
        public void Descansar() { /* Descansando... */ }
        public void Comer() { /* Comiendo... */ }
    }

    public class Gerente : ITrabajador, IDescansador, IComedor
    {
        public void Trabajar() { /* Gestionando proyectos... */ }
        public void Descansar() { /* Descansando... */ }
        public void Comer() { /* Comiendo... */ }
    }
}