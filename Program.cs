namespace Assignment_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathOperation add = MathOperationDelegate.Add;
            MathOperation sub = MathOperationDelegate.Sub;
            MathOperation mul = MathOperationDelegate.Mul;
            MathOperation div = MathOperationDelegate.Div;

            Console.WriteLine(add(10, 2));
            Console.WriteLine(sub(10, 2));
            Console.WriteLine(mul(10, 2));
            Console.WriteLine(div(10, 2));

            Console.WriteLine("========================================================");

            GenericCombine.Generic1();

            Console.WriteLine("========================================================");

            GenericCombine.Generic2();

            Console.WriteLine("========================================================");

            DemoService.Run();

        }
    }
}
