using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //solicitar e imprimir el nombre , la edad 
            //y la estatura de un alumno 
            // ademas mostrar e que año nacio 


            //ENTRADA (dclarar variables)
            string nombre; //nombre  :
            int edad; //edad    :
            float estatura;// estura :
            int anioDEnacimiento;//año :

            //PROCESO (logica)
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.Beep(800,500);
            Console.WriteLine("Ingrese su edad: ");
            edad  = int. Parse(Console .ReadLine());
            Console.Beep(1000, 700);
            Console.WriteLine("Ingrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1300, 1000);
            anioDEnacimiento = 2025 - edad;
            //SALIDA (mostrar los resultados)

            Console.WriteLine("Bienvenido!!!");
            Console.WriteLine(nombre + "tu edad es: " + edad);
            Console.WriteLine("tu naciste el año " +anioDEnacimiento);

        }
    }
}
