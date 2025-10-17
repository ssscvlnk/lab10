using System.Collections.Generic;
namespace Corutine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //foreach (int number in GenerateNumbers())
            //{
            //    Console.WriteLine($"Число: {number}");
            //}
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 85, 9, 87, 75, 67, 89, 90, 46, 48, 33, 31, 66 };
            //List<int> even_num = new List<int>();
            //foreach (var num in numbers)
            //{
            //    if (num % 2 == 0)
            //        even_num.Add(num);
            //}
            //List<int> multiplied = new List<int>();
            //foreach (var num in even_num)
            //{ 
            //    multiplied.Add(num * 10);
            //}
            //multiplied.Sort((a, b) => b.CompareTo(a));
            //foreach (var num in multiplied)
            //{
            //    Console.WriteLine(num);
            //}
            //var res = numbers.Where(n => n % 2 == 0)
            //    .Select(n => n * 10)
            //    .OrderByDescending(n => n);
            //foreach (var num in res)
            //{
            //    Console.WriteLine(num);
            //}
            List<string> names = new List<string> { "Анна", "Иван", "Мария", "Пётр" };
            //var linqLomgNames = names.Where(name => name.Length > 4);
            //foreach (var name in linqLomgNames)
            //{
            //    Console.WriteLine(name);
            //}
            //int linqMin = numbers.Min();
            //Console.WriteLine($"Минимальное число (с LINQ): {linqMin}");
            List<Student> students = new()
            {
                new Student { Name = "Polina", Score = 100},
                new Student { Name = "Denis", Score = 90},
                new Student { Name = "Masha", Score = 50},
                new Student { Name = "Oleg", Score = 65},
            };
            var goodstudents = students
                .Where(s => s.Score > 80)
                .OrderBy(s => s.Name);
            var averageScore = students.Average(s => s.Score);
            Console.WriteLine("Студенты с баллом > 80:");
            foreach (var s in goodstudents)
            {
                Console.WriteLine($"{s.Name} - {s.Score}");
            }
            Console.WriteLine($"Средний балл: {averageScore:F1}");
        }
        class Student
        {
            public string Name;
            public int Score;
        }
        static IEnumerable<int> GenerateNumbers()
        {
            Console.WriteLine("Началась генерация");
            yield return 1;
            Console.WriteLine("Пауза...");
            yield return 2;
            Console.WriteLine("Еще раз...");
            yield return 3;
            Console.WriteLine("Готово");
        }

    }
}
