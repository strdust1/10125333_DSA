using System;
using System.Text;

namespace BaiTapSapXep
{
    class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public double DiemMon1 { get; set; }
        public double DiemMon2 { get; set; }
        public double DiemMon3 { get; set; }

        public double DiemTrungBinh
        {
            get { return Math.Round((DiemMon1 + DiemMon2 + DiemMon3) / 3.0, 2); }
        }

        public void Nhap()
        {
            Console.Write("  Nhập mã sinh viên: ");
            MaSV = Console.ReadLine();
            Console.Write("  Nhập họ tên sinh viên: ");
            HoTen = Console.ReadLine();
            DiemMon1 = NhapDiem("  Nhập điểm môn 1: ");
            DiemMon2 = NhapDiem("  Nhập điểm môn 2: ");
            DiemMon3 = NhapDiem("  Nhập điểm môn 3: ");
        }

        private static double NhapDiem(string prompt)
        {
            double diem;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out diem) && diem >= 0 && diem <= 10)
                    return diem;
                Console.WriteLine("  -> Điểm không hợp lệ! Vui lòng nhập số từ 0 đến 10.");
            }
        }

        public void Xuat()
        {
            Console.WriteLine($"{MaSV,-12} | {HoTen,-25} | {DiemMon1,6:F2} | {DiemMon2,6:F2} | {DiemMon3,6:F2} | {DiemTrungBinh,8:F2}");
        }
    }

    class Program
    {
        // Sap xep chon (Selection Sort) tang dan theo Ho ten su dung string.CompareTo
        static void SapXepTheoHoTen(SinhVien[] ds, int n)
        {
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (string.Compare(ds[j].HoTen, ds[minIdx].HoTen, StringComparison.CurrentCultureIgnoreCase) < 0)
                    {
                        minIdx = j;
                    }
                }
                if (minIdx != i)
                {
                    SinhVien temp = ds[i];
                    ds[i] = ds[minIdx];
                    ds[minIdx] = temp;
                }
            }
        }

        static void HienThiDanhSach(SinhVien[] ds, int n)
        {
            Console.WriteLine(new string('-', 78));
            Console.WriteLine($"{"Mã SV",-12} | {"Họ Tên",-25} | {"Môn 1",6} | {"Môn 2",6} | {"Môn 3",6} | {"Điểm TB",8}");
            Console.WriteLine(new string('-', 78));
            for (int i = 0; i < n; i++)
            {
                ds[i].Xuat();
            }
            Console.WriteLine(new string('-', 78));
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int n;
            while (true)
            {
                Console.Write("Nhập số lượng sinh viên: ");
                if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                    break;
                Console.WriteLine("Số lượng sinh viên phải là số nguyên dương!");
            }

            SinhVien[] danhSach = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập thông tin sinh viên thứ {i + 1}:");
                danhSach[i] = new SinhVien();
                danhSach[i].Nhap();
            }

            Console.WriteLine("\n=== Danh sách sinh viên ban đầu ===");
            HienThiDanhSach(danhSach, n);

            SapXepTheoHoTen(danhSach, n);

            Console.WriteLine("\n=== Danh sách sinh viên sau khi sắp xếp theo họ tên ===");
            HienThiDanhSach(danhSach, n);

            Console.ReadKey();
        }
    }
}
