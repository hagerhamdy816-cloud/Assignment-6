using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{
    public delegate T Combine<T>(T a, T b);
    public delegate bool Filter<T>(T value);
    public class GenericCombine
    {
        public static void Generic1()
        {
            Combine<int> add = (a, b) => a + b;
            Combine<string> concatc = (a, b) => a + b;
            Combine<double> mul = (a, b) => a * b;

            Console.WriteLine(add(20, 2));
            Console.WriteLine(concatc("Hager", "Hamdy"));
            Console.WriteLine(mul(2.5, 2));
        }
        public static List<T> FilterList<T>(List<T> items, Func<T, bool> filter)
        {
            List<T> result = new();
            foreach (T item in items)
            {
                if (filter(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }

        public static void Generic2()
        {
            var nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var evens = FilterList(nums, x => x % 2 == 0);
            Action<List<int>> printList = list => Console.WriteLine(string.Join(", ", list));
            Console.Write("Even numbers: ");
            printList(evens);

            var names = new List<string> { "Ali", "Ahmed", "Sara", "Alaa", "Hager", "Omar" };
            var startsWithA = FilterList(names, s => s.StartsWith("A"));

            Action<List<string>> printStringList = list => Console.WriteLine(string.Join(", ", list));
            Console.Write("Names starting with A: ");
            printStringList(startsWithA);
        }



        public class Repository<T>
        {
            private List<T> items = new();
            public void Add(T item)
            {
                items.Add(item);
            }

            public List<T> GetAll()
            {
                return items;
            }

            public List<T> Filter(Func<T, bool> predicate)
            {
                List<T> result = new();
                foreach (var item in items)
                {
                    if (predicate(item))
                        result.Add(item);
                }
                return result;

            }
        }
    }
}
