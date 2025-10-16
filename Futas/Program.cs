using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Futas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double ksebesseg;
            double jelenlegisebesseg = 0;
            

            do
            {
                Console.WriteLine("Kezdő sebesség: ");
                ksebesseg = double.Parse(Console.ReadLine());

            } while (ksebesseg < 3.0 || ksebesseg > 5.0);

            for (int i = 0; i < 10; i++)
            {
                if (i < 5)
                {
                    jelenlegisebesseg += ksebesseg;
                }
                else if (i >= 9)
                {
                    jelenlegisebesseg -= ksebesseg;
                }
                Console.WriteLine($"{10 * (i + 1)}. méteren a futó sebessége {jelenlegisebesseg * 3.6} km/h ({jelenlegisebesseg} m/s)");
            }
            


        }
    }
}
