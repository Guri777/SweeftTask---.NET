using ConsoleApp14.Concurency;
using ConsoleApp14.Countries;
using Microsoft.EntityFrameworkCore;
using SchoolEntityFramework;
using SchoolEntityFramework.Entities;
using SchoolEntityFramework.TeacherService;
using System;

namespace ConsoleApp14
{
    internal class Program
    {
        static async Task Main(string[] args)
        {


            using var db = new SchoolContext(new DbContextOptions<SchoolContext>());
            db.Database.Migrate();

            // Seed once for the demo
            if (!db.Teachers.Any())
            {
                var t = new Teacher { FirstName = "Nino", LastName = "Beridze", Gender = 'F', Subject = "Math" };
                var p = new Pupil { FirstName = "გიორგი", LastName = "Abashidze", Gender = 'M', Class = "10A" };
                t.Pupils.Add(p);
                db.AddRange(t, p);
                db.SaveChanges();
            }

            var service = new TeacherService(db);
            var teachers = service.GetAllTeachersByStudent("გიორგი");

            Console.WriteLine("მასწავლებლები, რომლებიც ასწავლიან გიორგი-ს:");
            foreach (var t in teachers) Console.WriteLine($"{t.FirstName} {t.LastName}");

            // Algorithms
            Console.WriteLine(IsPalindrome("abba"));                 // True
            Console.WriteLine(MinSplit(87));                         // 6
            Console.WriteLine(NotContains(new[] { 3, 4, -1, 1 }));   // 2
            Console.WriteLine(IsProperly("(())()"));                 // True
            Console.WriteLine(CountWaysRec(5));                      // 8

            // Countries files
            CountryFiles.GenerateCountryDataFiles();
            Console.WriteLine("Countries folder created with .txt files.");

            // Concurrency demo
            await ExecuteConcurency();


        }

        static async Task ExecuteConcurency()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Running... (press ENTER to stop)\n");

            await BinaryStreamer.RunAsync();

            Console.ResetColor();
            Console.WriteLine("\nStopped.");
        }

        public static bool IsPalindrome(string text)
        {
            if (string.IsNullOrEmpty(text)) return true;
            int start = 0;
            int end = text.Length - 1;

            while (start <= end)
            {
                if (text[start] == text[end])
                {
                    end--;
                    start++;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        public static int MinSplit(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            int[] coins = { 50, 20, 10, 5, 1 };
            int count = 0;
            foreach (int c in coins)
            {
                count += amount / c;
                amount %= c;
                if (amount == 0) break;
            }
            return count;
        }

        public static int NotContains(int[] nums)
        {
            if (nums == null || nums.Length == 0) return 1;
            int n = nums.Length;

            for (int i = 0; i < n; i++)
            {
                while (nums[i] >= 1 && nums[i] <= n && nums[nums[i] - 1] != nums[i])
                {
                    int j = nums[i] - 1;
                    (nums[i], nums[j]) = (nums[j], nums[i]);
                }
            }
            for (int i = 0; i < n; i++)
                if (nums[i] != i + 1) return i + 1;

            return n + 1;
        }

        public static bool IsProperly(string? sequence)
        {
            if (sequence is null) return false;
            int count = 0;

            foreach (char c in sequence)
            {
                if (c == '(') count++;
                else if (c == ')')
                {
                    if (--count < 0) return false;
                }
                else
                {
                    return false;
                }
            }
            return count == 0;
        }

        public static long CountWaysRec(int n)
        {
            if (n < 0) return 0;
            if (n <= 1) return 1;
            return CountWaysRec(n - 1) + CountWaysRec(n - 2);
        }
    }
}
