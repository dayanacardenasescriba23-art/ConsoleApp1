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
            int n1, n2, n3, pro;
            Console.WriteLine("Ingrese 3 notas");
            n1 = int.Parse(Console.ReadLine());
            n2 = int.Parse(Console.ReadLine());
            n3 = int.Parse(Console.ReadLine());

            pro = (n1 + n2 + n3 )/ 3;
            Console.WriteLine("El resultado del promedio es :" + pro);



        }
    }
}
