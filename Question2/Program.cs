using System;
using System.Diagnostics;

namespace Question2_Optimization
{
    public struct PointStruct { public int X, Y; }
    public class PointClass { public int X, Y; }

    class Program
    {
        const int ARRAY_SIZE = 1000000;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Demo Question 2: Memory & Performance Benchmark ===\n");

            // --- TEST 1: STRUCT ARRAY ---
            // Garbage Collection trước khi đo để kết quả chính xác
            GC.Collect();
            GC.WaitForPendingFinalizers();
            long startMem = GC.GetTotalMemory(true);

            PointStruct[] structArray = new PointStruct[ARRAY_SIZE];
            
            long endMem = GC.GetTotalMemory(true);
            Console.WriteLine($"Memory used by Struct Array: {endMem - startMem:N0} bytes");

            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                structArray[i].X = i;
                structArray[i].Y = i + 1;
            }
            sw.Stop();
            Console.WriteLine($"Access time for Struct Array: {sw.ElapsedMilliseconds} ms\n");

            // --- TEST 2: CLASS ARRAY ---
            structArray = null; // Giải phóng để đo cái mới
            GC.Collect();
            GC.WaitForPendingFinalizers();
            startMem = GC.GetTotalMemory(true);

            PointClass[] classArray = new PointClass[ARRAY_SIZE];
            // Mới khởi tạo mảng chứa null, giờ phải khởi tạo từng object
            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                classArray[i] = new PointClass();
            }

            endMem = GC.GetTotalMemory(true);
            Console.WriteLine($"Memory used by Class Array: {endMem - startMem:N0} bytes");

            sw.Restart();
            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                classArray[i].X = i;
                classArray[i].Y = i + 1;
            }
            sw.Stop();
            Console.WriteLine($"Access time for Class Array: {sw.ElapsedMilliseconds} ms");

            Console.ReadKey();
        }
    }
}