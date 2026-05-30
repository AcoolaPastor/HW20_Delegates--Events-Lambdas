using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW20_Delegates__Events_Lambdas
{
    internal class Program
    {
        delegate double MyDelegate(double r);
        static void Main(string[] args)
        {
            Console.WriteLine("");
            double rad = Convert.ToDouble(Console.ReadLine());
            MyDelegate myDelegate = CalcRound;
            double round = myDelegate(rad);
            Console.WriteLine(round);

            MyDelegate myDelegate1 = CalcSquare;
            double square = myDelegate1(rad);
            Console.WriteLine(square);

            MyDelegate myDelegate2 = CalcVolume;
            double v = myDelegate2(rad);
            Console.WriteLine(v);

        }
        //-длину окружности по формуле D = 2 * π*R;
        //-площадь круга по формуле S = π* R²;
        //-объем шара.Формула V = 4 / 3 * π * R³. 
        static double CalcRound(double r) => 2 * Math.PI * r;
        static double CalcSquare(double r) => Math.PI * r * r;
        static double CalcVolume(double r) => 4 / 3 * Math.PI * r * r * r;
    }

}
