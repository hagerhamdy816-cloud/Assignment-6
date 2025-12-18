using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assignment_6.GenericCombine;

namespace Assignment_6
{
    public class DemoService
    {
        public static void Run()
        {
            Repository<int> repo = new Repository<int>();
            repo.Add(90);
            repo.Add(85);
            repo.Add(100);

            var passed = repo.Filter(score => score >= 50);

            var report = new
            {
                TotalStudents = repo.GetAll().Count,
                PassedStudents = passed.Count
            };

            Console.WriteLine($"Total: {report.TotalStudents}");
            Console.WriteLine($"Passed: {report.PassedStudents}");

        }
    }
}
