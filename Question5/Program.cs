using System;
using System.Drawing;       // Cần cài gói System.Drawing.Common
using System.Drawing.Text;  
using System.IO;
using System.Text;          

namespace Question5_MembershipCard
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Question 5: Membership Card Generator ===\n");

            string fontFileName = "3OF9_NEW.TTF";
            string cardData = "SYSTEMS_PROG_2026";
            
            // ---  TÌM FILE FONT ---
            string baseDir = AppDomain.CurrentDomain.BaseDirectory; 
            string fontPath = Path.Combine(baseDir, fontFileName);

            // Kiểm tra xem file có thật sự ở đó không
            if (!File.Exists(fontPath))
            {
                // Nếu chưa có trong bin, thử tìm ở thư mục gốc Project
                // Lùi ra 3 cấp thư mục: bin -> Debug -> net8.0 -> ProjectFolder
                string projectPath = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..", fontFileName));
                if (File.Exists(projectPath))
                {
                    fontPath = projectPath;
                }
            }

            // --- KIỂM TRA LẦN CUỐI ---
            if (!File.Exists(fontPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Lỗi] KHÔNG TÌM THẤY FILE FONT!");
                Console.WriteLine($"- Đã tìm tại: {fontPath}");
                Console.WriteLine("- Hãy đảm bảo file '3OF9_NEW.TTF' nằm cạnh file Program.cs");
                Console.WriteLine("- Và file .csproj đã được cấu hình <CopyToOutputDirectory>Always</CopyToOutputDirectory>");
                Console.ResetColor();
                return; // Dừng chương trình
            }

            Console.WriteLine($"[OK] Đã tìm thấy font tại: {fontPath}");

            // --- 3. TẢI FONT VÀ VẼ THẺ ---
            try 
            {
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile(fontPath);
                
                // Lấy font vừa load (Size 40 để dễ đọc)
                Font barcodeFont = new Font(pfc.Families[0], 40, FontStyle.Regular);
                Console.WriteLine($"[System] Đã nạp font thành công: {pfc.Families[0].Name}");

                // Tạo ảnh bitmap
                int width = 500;
                int height = 300;
                
                using (Bitmap bmp = new Bitmap(width, height))
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    // Vẽ Khung
                    Pen borderPen = new Pen(Color.Navy, 8);
                    g.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);

                    // Vẽ Tiêu đề
                    Font titleFont = new Font("Arial", 22, FontStyle.Bold);
                    g.DrawString("UEH STUDENT CARD", titleFont, Brushes.Navy, new PointF(90, 30));

                    // Vẽ Thông tin
                    Font infoFont = new Font("Arial", 14, FontStyle.Regular);
                    g.DrawString("Name: Do Tran Huy Vu", infoFont, Brushes.Black, new PointF(40, 100));
                    g.DrawString("Class: Systems Programming", infoFont, Brushes.Black, new PointF(40, 130));
                    g.DrawString("ID: 3123102xxxx", infoFont, Brushes.Black, new PointF(40, 160));

                    // Vẽ Mã vạch (Quan trọng: Thêm dấu * ở đầu và cuối)
                    string barcodeText = $"*{cardData}*"; 
                    
                    // Canh giữa mã vạch
                    SizeF barcodeSize = g.MeasureString(barcodeText, barcodeFont);
                    float xBarcode = (width - barcodeSize.Width) / 2;
                    
                    g.DrawString(barcodeText, barcodeFont, Brushes.Black, new PointF(xBarcode, 200));

                    // Lưu ảnh ra file
                    string output = "MembershipCard_Code39.png";
                    bmp.Save(output, System.Drawing.Imaging.ImageFormat.Png);
                    
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n[Thành công] Đã in thẻ ra file: {Path.GetFullPath(output)}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Lỗi Xử Lý Ảnh] {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}