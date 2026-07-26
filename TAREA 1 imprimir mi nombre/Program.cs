using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAREA_1_imprimir_mi_nombre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ciudad;
            
            //TAREA: Imprimir su nombre, apellido, edad y ciudad de residencia. 
            Console.WriteLine("Nombre: Alejandro");
            Console.WriteLine("Apellido: Sacristan");
            Console.WriteLine("Edad: 31");
            Console.Write("Digite su ciudad de residencia: ");
            ciudad = Console.ReadLine();
            Console.WriteLine("Ciudad de residencia: {0}", ciudad);
            Console.ReadKey();  
        }
    }
}
