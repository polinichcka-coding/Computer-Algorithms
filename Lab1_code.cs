using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA_of_CA_lab1
{
    internal class Program
    {
        static long opCount = 0;

        static void Main(string[] args)
        {
            // TASK 1: RECURRENCES 
            int[] sizesR1 = { 10, 100, 1000, 5000, 10000 };
            int[] sizesR2 = { 10, 20, 30, 40, 50 };

            Console.WriteLine(" TASK 1: RECURRENCE 1 [T(n) = 2T(n/5) + 1] ===");
            Console.WriteLine("n\t| Operations\t| Time (ms)");
            foreach (int n in sizesR1)
            {
                opCount = 0;
                int[] myArray = new int[1];
                Stopwatch sw = Stopwatch.StartNew();
                R1(ref myArray, n);
                sw.Stop();
                Console.WriteLine($"{n}\t| {opCount}\t\t| {sw.Elapsed.TotalMilliseconds:F4}");
            }

            Console.WriteLine("\n TASK 1: RECURRENCE 2 [T(n) = T(n/9) + T(n/2) + n^3] ===");
            Console.WriteLine("n\t| Operations\t| Time (ms)");
            foreach (int n in sizesR2)
            {
                opCount = 0;
                int[] myArray = new int[n + 1];
                Stopwatch sw = Stopwatch.StartNew();
                R2(ref myArray, n);
                sw.Stop();
                Console.WriteLine($"{n}\t| {opCount}\t| {sw.Elapsed.TotalMilliseconds:F4}");
            }

            // TASK 2: SORTING ALGORITHMS 
            int[] sortSizes = { 100, 500, 1000, 2000, 5000 };
            Console.WriteLine("\n TASK 2: SORTING COMPARISON");
            Console.WriteLine("{0,-12} | {1,-7} | {2,-10} | {3,-15} | {4,-15}", "Algorithm", "Case", "n", "Operations", "Time (ms)");
            Console.WriteLine(new string('-', 70));

            foreach (int n in sortSizes)
            {
                RunSortTest("Bubble", n, true);
                RunSortTest("Bubble", n, false);
                RunSortTest("Selection", n, true);
                RunSortTest("Selection", n, false);
            }
        }

        // TASK 1 METHODS
        public static void R1(ref int[] a, int n)
        {
            opCount++;
            if (n > 1)                                   // Costs: c1 | Times: 1
            {
                R1(ref a, n / 5);                        // Costs: T(n/5) | Times: 1
                R1(ref a, n / 5);                        // Costs: T(n/5) | Times: 1

                a[0]++;                                  // Costs: c3 | Times: 1
                opCount++;
            }
            else { return; }                             // Costs: c3 | Times: 1
        }

        public static void R2(ref int[] a, int n)
        {
            opCount++;
            if (n > 1)                                   // Costs: c1 | Times: 1
            {
                R2(ref a, n / 9);                        // Costs: T(n/9) | Times: 1
                R2(ref a, n / 2);                        // Costs: T(n/2) | Times: 1

                for (int i = 0; i < n; i++)              // Costs: c2 | Times: n+1
                {
                    for (int j = 0; j < n; j++)          // Costs: c2 | Times: n^2+1
                    {
                        for (int l = 0; l < n; l++)      // Costs: c2 | Times: n^3+1
                        {
                            a[l]++;                      // Costs: c3 | Times: n^3
                            opCount++;
                        }
                    }
                }
            }
            else { return; }
        }

        // TASK 2 METHODS 
        static void RunSortTest(string algoName, int n, bool isBestCase)
        {
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
                arr[i] = isBestCase ? i : (n - i);

            opCount = 0;
            Stopwatch sw = Stopwatch.StartNew();

            if (algoName == "Bubble") BubbleSort(arr); 
            else SelectionSort(arr);

            sw.Stop();

            string caseName = isBestCase ? "Best" : "Worst";
            Console.WriteLine("{0,-12} | {1,-7} | {2,-10} | {3,-15} | {4,-15:F4}",
                algoName, caseName, n, opCount, sw.Elapsed.TotalMilliseconds);
        }
        public static void BubbleSort(int[] a)
        {
            int n = a.Length;                               //c3: 1
            for (int i = 0; i < n - 1; i++)                 //c2: n
            {
                for (int j = 0; j < n - i - 1; j++)         //c2: n(n-1)/2 + (n-1)
                {
                    if (a[j] > a[j + 1])                    //c1: n(n-1)/2
                    {
                        int temp = a[j];                    //c3: n(n-1)/2
                        a[j] = a[j + 1];
                        a[j + 1] = temp;
                        opCount++;
                    }
                    opCount++;                              //c3: n(n-1)/2
                }
            }
        }
        public static void SelectionSort(int[] a)
        {
            int n = a.Length;                              //c3: 1
            for (int i = 0; i < n - 1; i++)                //c2: n
            {
                int min_idx = i;                           //c3: n
                for (int j = i + 1; j < n; j++)            //c2: n(n-1)/2+(n-1)
                {
                    if (a[j] < a[min_idx])                //c1: n(n-1)/2
                    {
                        min_idx = j;                      //c3: n(n-1)/2
                    }
                    opCount++;                            //c3: n(n-1)/2
                }
                int temp = a[min_idx];                    //c3: n
                a[min_idx] = a[i];
                a[i] = temp;
                opCount += 3;
            }
        }

    }
}