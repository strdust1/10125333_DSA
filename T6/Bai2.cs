using System;

public class SinhVien
{
    public string MaSinhVien { get; set; }
    public string TenSinhVien { get; set; }
    public double DiemTrungBinh { get; set; }

    public SinhVien(string maSinhVien, string tenSinhVien, double diemTrungBinh)
    {
        MaSinhVien = maSinhVien;
        TenSinhVien = tenSinhVien;
        DiemTrungBinh = diemTrungBinh;
    }
}

public class Nut
{
    public SinhVien DuLieu;
    public Nut Trai;
    public Nut Phai;

    public Nut(SinhVien sinhVien)
    {
        DuLieu = sinhVien;
        Trai = null;
        Phai = null;
    }
}

public class Program
{
    static Nut goc = null;

    static Nut ThemSinhVien(Nut nut, SinhVien sinhVien)
    {
        if (nut == null)
            return new Nut(sinhVien);

        int ketQua = string.Compare(
            sinhVien.MaSinhVien, nut.DuLieu.MaSinhVien,
            StringComparison.OrdinalIgnoreCase);

        if (ketQua < 0)
            nut.Trai = ThemSinhVien(nut.Trai, sinhVien);
        else if (ketQua > 0)
            nut.Phai = ThemSinhVien(nut.Phai, sinhVien);
        else
            Console.WriteLine("Mã sinh viên đã tồn tại.");

        return nut;
    }

    static Nut TimKiemSinhVien(Nut nut, string maSinhVien)
    {
        if (nut == null)
            return null;

        int ketQua = string.Compare(
            maSinhVien, nut.DuLieu.MaSinhVien,
            StringComparison.OrdinalIgnoreCase);

        if (ketQua == 0)
            return nut;

        if (ketQua < 0)
            return TimKiemSinhVien(nut.Trai, maSinhVien);

        return TimKiemSinhVien(nut.Phai, maSinhVien);
    }

    static Nut TimNutNhoNhat(Nut nut)
    {
        while (nut != null && nut.Trai != null)
            nut = nut.Trai;

        return nut;
    }

    static Nut XoaSinhVien(Nut nut, string maSinhVien)
    {
        if (nut == null)
            return null;

        int ketQua = string.Compare(
            maSinhVien, nut.DuLieu.MaSinhVien,
            StringComparison.OrdinalIgnoreCase);

        if (ketQua < 0)
        {
            nut.Trai = XoaSinhVien(nut.Trai, maSinhVien);
        }
        else if (ketQua > 0)
        {
            nut.Phai = XoaSinhVien(nut.Phai, maSinhVien);
        }
        else
        {
            if (nut.Trai == null)
                return nut.Phai;

            if (nut.Phai == null)
                return nut.Trai;

            Nut nutNhoNhat = TimNutNhoNhat(nut.Phai);
            nut.DuLieu = nutNhoNhat.DuLieu;
            nut.Phai = XoaSinhVien(nut.Phai, nutNhoNhat.DuLieu.MaSinhVien);
        }

        return nut;
    }

    static void HienThiDanhSach(Nut nut)
    {
        if (nut == null)
            return;

        HienThiDanhSach(nut.Trai);

        Console.WriteLine("{0,-15}{1,-30}{2:F2}",
            nut.DuLieu.MaSinhVien,
            nut.DuLieu.TenSinhVien,
            nut.DuLieu.DiemTrungBinh);

        HienThiDanhSach(nut.Phai);
    }

    static SinhVien NhapSinhVien()
    {
        Console.Write("Nhập mã sinh viên: ");
        string ma = Console.ReadLine() ?? "";

        Console.Write("Nhập tên sinh viên: ");
        string ten = Console.ReadLine() ?? "";

        double diem;
        Console.Write("Nhập điểm trung bình: ");

        while (!double.TryParse(Console.ReadLine(), out diem) || diem < 0 || diem > 10)
            Console.Write("Điểm không hợp lệ. Nhập lại (0 - 10): ");

        return new SinhVien(ma, ten, diem);
    }

    static void Them()
    {
        SinhVien sinhVien = NhapSinhVien();

        Nut daTonTai = TimKiemSinhVien(goc, sinhVien.MaSinhVien);

        if (daTonTai != null)
        {
            Console.WriteLine("Mã sinh viên đã tồn tại.");
            return;
        }

        goc = ThemSinhVien(goc, sinhVien);
        Console.WriteLine("Đã thêm sinh viên.");
    }

    static void TimKiem()
    {
        Console.Write("Nhập mã sinh viên cần tìm: ");
        string ma = Console.ReadLine() ?? "";

        Nut ketQua = TimKiemSinhVien(goc, ma);

        if (ketQua == null)
        {
            Console.WriteLine("Không tìm thấy sinh viên.");
        }
        else
        {
            Console.WriteLine("Thông tin sinh viên:");
            Console.WriteLine("Mã sinh viên: " + ketQua.DuLieu.MaSinhVien);
            Console.WriteLine("Tên sinh viên: " + ketQua.DuLieu.TenSinhVien);
            Console.WriteLine("Điểm trung bình: " + ketQua.DuLieu.DiemTrungBinh);
        }
    }

    static void Xoa()
    {
        Console.Write("Nhập mã sinh viên cần xóa: ");
        string ma = Console.ReadLine() ?? "";

        if (TimKiemSinhVien(goc, ma) == null)
        {
            Console.WriteLine("Không tìm thấy sinh viên cần xóa.");
            return;
        }

        goc = XoaSinhVien(goc, ma);
        Console.WriteLine("Đã xóa sinh viên.");
    }

    static void HienThi()
    {
        if (goc == null)
        {
            Console.WriteLine("Danh sách sinh viên đang trống.");
            return;
        }

        Console.WriteLine("\nDANH SÁCH SINH VIÊN THEO MÃ TĂNG DẦN");
        Console.WriteLine("{0,-15}{1,-30}{2}",
            "Mã sinh viên", "Tên sinh viên", "Điểm trung bình");

        HienThiDanhSach(goc);
    }

    public static void Main()
    {
        int luaChon;

        do
        {
            Console.WriteLine("\n===== QUẢN LÝ SINH VIÊN BẰNG CÂY BST =====");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Tìm kiếm sinh viên");
            Console.WriteLine("3. Xóa sinh viên");
            Console.WriteLine("4. Hiển thị danh sách sinh viên");
            Console.WriteLine("0. Thoát");
            Console.Write("Nhập lựa chọn: ");

            if (!int.TryParse(Console.ReadLine(), out luaChon))
            {
                Console.WriteLine("Lựa chọn không hợp lệ.");
                continue;
            }

            switch (luaChon)
            {
                case 1:
                    Them();
                    break;
                case 2:
                    TimKiem();
                    break;
                case 3:
                    Xoa();
                    break;
                case 4:
                    HienThi();
                    break;
                case 0:
                    Console.WriteLine("Đã thoát chương trình.");
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                    break;
            }
        } while (luaChon != 0);
    }
}
