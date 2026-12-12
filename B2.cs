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
            Console.Write("  Nhap Ma sinh vien: ");
            MaSV = Console.ReadLine();
            Console.Write("  Nhap Ho ten sinh vien: ");
            HoTen = Console.ReadLine();
            DiemMon1 = NhapDiem("  Nhap Diem mon 1: ");
            DiemMon2 = NhapDiem("  Nhap Diem mon 2: ");
            DiemMon3 = NhapDiem("  Nhap Diem mon 3: ");
        }

        private static double NhapDiem(string prompt)
        {
            double diem;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out diem) && diem >= 0 && diem <= 10)
                    return diem;
                Console.WriteLine("  -> Diem khong hop le! Vui long nhap so tu 0 den 10.");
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
            Console.WriteLine($"{"Ma SV",-12} | {"Ho Ten",-25} | {"Mon 1",6} | {"Mon 2",6} | {"Mon 3",6} | {"Diem TB",8}");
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
                Console.Write("Nhap so luong sinh vien: ");
                if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                    break;
                Console.WriteLine("So luong sinh vien phai la so nguyen duong!");
            }

            SinhVien[] danhSach = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap thong tin sinh vien thu {i + 1}:");
                danhSach[i] = new SinhVien();
                danhSach[i].Nhap();
            }

            Console.WriteLine("\n=== DANH SACH SINH VIEN BAN DAU ===");
            HienThiDanhSach(danhSach, n);

            SapXepTheoHoTen(danhSach, n);

            Console.WriteLine("\n=== DANH SACH SINH VIEN SAU KHI SAP XEP THEO HO TEN ===");
            HienThiDanhSach(danhSach, n);

            Console.ReadKey();
        }
    }
}
