using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_example2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            calculation obj = new calculation();
            int res1 = obj.Addition(10, 5);
            Console.WriteLine("Addition result is:" + res1);
            res1 = obj.subtarction(10, 5);
            Console.WriteLine("subraction result is:" + res1);
            res1 = obj.multiplication(10, 5);
            Console.WriteLine("mul result is:" + res1);
            double res2 = obj.divison(10, 5);
            Console.WriteLine("division result is:" + res2);
            Console.ReadLine();
        }
    }
}
