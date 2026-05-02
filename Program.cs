using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Разработать структуру для решения линейного уравнения 0=kx+b. Коэффициенты уравнения k, b реализовать с помощью полей вещественного типа.
//Для решения уравнения предусмотреть метод Root. Создать экземпляр разработанной структуры. Осуществить использование экземпляра в программе.
namespace HW11_Structure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("0=kx+b\nВведите параметры k и b:");
            double a = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());

            Linear lin = new Linear(a, b);
            Console.WriteLine(lin.Root());
            Console.ReadKey();
        }
    }
}
