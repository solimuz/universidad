using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyect
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Solicitar e imprimir el nombre , la edad
            //y la estatura de un alumno
            //ademas mostrar en que año nacio

            //ENTRADA (declarar variables)

            string nombre; //nombre : juan perez
            int edad; //edad : 20
            double estatura; //estatura :1.78
            int anioDenacimiento;

            //float:12332.123456789
            //double:123.1234567889123456789
            //decimal:10.123456789123456789123456789

            //PROCESO (logica)
            Console.WriteLine("ingrese su nombre: "); 
            nombre = Console.ReadLine();//Leer ingresado x teclado
            Console.Beep(1000, 500);
            Console.WriteLine("ingrese su eddad:");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(1000, 700);
            Console.WriteLine("ingrese su estatura");
            estatura = double.Parse(Console.ReadLine());
            Console.Beep(1000, 700);

            anioDenacimiento = 2025 - edad;


            //SALIDA (mostrar los resultados)
            Console.WriteLine("Bienvenido!!!!");
            Console.WriteLine("tu edad es: " + (edad ));
            Console.WriteLine("tu naciste el año: " + (anioDenacimiento));
         

           //Detener la pantalla
           Console.ReadLine();
                
        }
    }
}
