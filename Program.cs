using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa el ángulo en grados:");
            double angulo = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingresa el radio del círculo:");
            double radio = Convert.ToDouble(Console.ReadLine());

            double area = (angulo / 360) * Math.PI * Math.Pow(radio, 2);

            Console.WriteLine($"El área del sector circular es: {area:F2}");
        }
    }
}
}
