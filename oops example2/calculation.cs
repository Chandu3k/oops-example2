using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_example2
{
    internal class calculation
    {
        //method is used to perform some logic and return the data.if don't want to return the data then you can go for void return type method.
        public int Addition(int a, int b)
        {
            int c = a + b;
            return c;
        }
        public int subtarction(int a, int b)
        {
            int c = a - b;
            return c;
        }
        public int multiplication(int a, int b)
        {
            int c = a * b;
            return c;
        }
        public double divison(int a, int b)
        {
            double c = a / b;
            return c;
        }
    }
}
