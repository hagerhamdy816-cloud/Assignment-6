using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{
    public delegate int MathOperation(int x, int y);
    public class MathOperationDelegate
    {
        public static int Add(int x, int y) => x + y;
        public static int Sub(int x, int y) => x - y;
        public static int Mul(int x, int y) => x* y;
        public static int Div(int x, int y) => x/y;

    }
}
