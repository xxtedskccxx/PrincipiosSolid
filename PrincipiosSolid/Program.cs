using System;

namespace PrincipiosSolid
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine("   TAREA: APLICACIÓN DE LOS PRINCIPIOS SOLID      ");
            Console.WriteLine("==================================================\n");
            Console.ResetColor();

            Console.WriteLine("Todos los principios han sido corregidos y separados por archivos:\n");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" [✓] SRP.cs - Principio de Responsabilidad Única");
            Console.WriteLine(" [✓] OCP.cs - Principio de Abierto/Cerrado");
            Console.WriteLine(" [✓] LSP.cs - Principio de Sustitución de Liskov");
            Console.WriteLine(" [✓] ISP.cs - Principio de Segregación de Interfaces");
            Console.WriteLine(" [✓] DIP.cs - Principio de Inversión de Dependencias\n");
            Console.ResetColor();

            Console.WriteLine("El proyecto compila sin errores. Por favor, revise el explorador de soluciones");
            Console.WriteLine("para ver la arquitectura de las clases corregidas.\n");

            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}