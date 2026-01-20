using System;

namespace Question1_ValueVsReference
{
    // Định nghĩa Struct (Value Type) - Lưu trữ trên Stack (hoặc inline trong heap object)
    public struct PointStruct
    {
        public int X;
        public int Y;
        public PointStruct(int x, int y) { X = x; Y = y; }
    }

    // Định nghĩa Class (Reference Type) - Lưu trữ trên Heap Managed
    public class PointClass
    {
        public int X;
        public int Y;
        public PointClass(int x, int y) { X = x; Y = y; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Demo Question 1: Value Type vs Reference Type ===\n");

            // --- STRUCT ---
            PointStruct ps1 = new PointStruct(10, 10);
            PointStruct ps2 = ps1; // Copy toàn bộ giá trị của ps1 sang ps2 (vùng nhớ mới)

            ps2.X = 20; // Chỉ thay đổi ps2, ps1 vẫn giữ nguyên

            Console.WriteLine("-> Struct (Value Type):");
            Console.WriteLine($"ps1.X: {ps1.X} (Khong doi)");
            Console.WriteLine($"ps2.X: {ps2.X} (Da thay doi)");

            // --- CLASS ---
            PointClass pc1 = new PointClass(10, 10);
            PointClass pc2 = pc1; // Copy địa chỉ ô nhớ (cả 2 cùng trỏ về 1 object trên Heap)

            pc2.X = 20; // Thay đổi qua pc2 sẽ ảnh hưởng tới pc1

            Console.WriteLine("\n-> Class (Reference Type):");
            Console.WriteLine($"pc1.X: {pc1.X} (Bi thay doi theo)");
            Console.WriteLine($"pc2.X: {pc2.X} (Da thay doi)");

            Console.ReadKey();
        }
    }
}