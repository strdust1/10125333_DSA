using System;
using System.Collections.Generic;

public class NguoiDung
{
    public string Ten { get; set; }
    public string SoDienThoai { get; set; }

    public NguoiDung(string ten, string soDienThoai)
    {
        Ten = ten;
        SoDienThoai = soDienThoai;
    }
}

public class Program
{
    static List<NguoiDung> danhSach = new List<NguoiDung>();

    static void NhapDanhSach()
    {
        Console.Write("Nhập số lượng người dùng: ");
        if (!int.TryParse(Console.ReadLine(), out int soLuong) || soLuong < 0)
        {
            Console.WriteLine("Số lượng không hợp lệ.");
            return;
        }

        for (int i = 0; i < soLuong; i++)
        {
            Console.WriteLine("\nNgười dùng thứ " + (i + 1) + ":");
            Console.Write("Nhập tên: ");
            string ten = Console.ReadLine() ?? "";

            Console.Write("Nhập số điện thoại: ");
            string soDienThoai = Console.ReadLine() ?? "";

            danhSach.Add(new NguoiDung(ten, soDienThoai));
        }
    }

    static void HienThiDanhSach()
    {
        if (danhSach.Count == 0)
        {
            Console.WriteLine("Danh bạ hiện đang trống.");
            return;
        }

        Console.WriteLine("\nDANH SÁCH NGƯỜI DÙNG");
        Console.WriteLine("{0,-5}{1,-30}{2}", "STT", "Tên người dùng", "Số điện thoại");

        for (int i = 0; i < danhSach.Count; i++)
        {
            Console.WriteLine("{0,-5}{1,-30}{2}",
                i + 1, danhSach[i].Ten, danhSach[i].SoDienThoai);
        }
    }

    static void TimKiemTuanTu()
    {
        Console.WriteLine("1. Tìm theo tên");
        Console.WriteLine("2. Tìm theo số điện thoại");
        Console.Write("Chọn cách tìm kiếm: ");

        string luaChon = Console.ReadLine() ?? "";
        Console.Write("Nhập thông tin cần tìm: ");
        string tuKhoa = Console.ReadLine() ?? "";

        bool timThay = false;

        for (int i = 0; i < danhSach.Count; i++)
        {
            bool khop = luaChon == "1"
                ? danhSach[i].Ten.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
                : luaChon == "2" && danhSach[i].SoDienThoai.Contains(tuKhoa);

            if (khop)
            {
                Console.WriteLine("Tìm thấy: {0} - {1}",
                    danhSach[i].Ten, danhSach[i].SoDienThoai);
                timThay = true;
            }
        }

        if (!timThay)
            Console.WriteLine("Không tìm thấy người dùng.");
    }

    static void SapXepTheoTen()
    {
        danhSach.Sort((a, b) =>
            StringComparer.CurrentCultureIgnoreCase.Compare(a.Ten, b.Ten));

        Console.WriteLine("Đã sắp xếp danh sách theo tên.");
    }

    static void TimKiemNhiPhan()
    {
        if (danhSach.Count == 0)
        {
            Console.WriteLine("Danh bạ hiện đang trống.");
            return;
        }

        SapXepTheoTen();

        Console.Write("Nhập tên người dùng cần tìm: ");
        string tenCanTim = Console.ReadLine() ?? "";

        int trai = 0;
        int phai = danhSach.Count - 1;
        bool timThay = false;

        while (trai <= phai)
        {
            int giua = trai + (phai - trai) / 2;
            int ketQua = StringComparer.CurrentCultureIgnoreCase.Compare(
                danhSach[giua].Ten, tenCanTim);

            if (ketQua == 0)
            {
                int dau = giua;
                int cuoi = giua;

                while (dau > 0 &&
                    StringComparer.CurrentCultureIgnoreCase.Compare(
                        danhSach[dau - 1].Ten, tenCanTim) == 0)
                    dau--;

                while (cuoi < danhSach.Count - 1 &&
                    StringComparer.CurrentCultureIgnoreCase.Compare(
                        danhSach[cuoi + 1].Ten, tenCanTim) == 0)
                    cuoi++;

                for (int i = dau; i <= cuoi; i++)
                {
                    Console.WriteLine("Tìm thấy: {0} - {1}",
                        danhSach[i].Ten, danhSach[i].SoDienThoai);
                }

                timThay = true;
                break;
            }

            if (ketQua < 0)
                trai = giua + 1;
            else
                phai = giua - 1;
        }

        if (!timThay)
            Console.WriteLine("Không tìm thấy người dùng.");
    }

    static void ThemNguoiDung()
    {
        Console.Write("Nhập tên người dùng: ");
        string ten = Console.ReadLine() ?? "";

        Console.Write("Nhập số điện thoại: ");
        string soDienThoai = Console.ReadLine() ?? "";

        danhSach.Add(new NguoiDung(ten, soDienThoai));
        Console.WriteLine("Đã thêm người dùng.");
    }

    static void XoaNguoiDung()
    {
        Console.Write("Nhập số điện thoại của người dùng cần xóa: ");
        string soDienThoai = Console.ReadLine() ?? "";

        int soLuongXoa = danhSach.RemoveAll(
            nguoiDung => nguoiDung.SoDienThoai == soDienThoai);

        if (soLuongXoa > 0)
            Console.WriteLine("Đã xóa {0} người dùng.", soLuongXoa);
        else
            Console.WriteLine("Không tìm thấy số điện thoại cần xóa.");
    }

    public static void Main()
    {
        int luaChon;

        do
        {
            Console.WriteLine("\n===== QUẢN LÝ DANH BẠ =====");
            Console.WriteLine("1. Nhập danh sách người dùng");
            Console.WriteLine("2. Tìm kiếm tuần tự");
            Console.WriteLine("3. Tìm kiếm nhị phân theo tên");
            Console.WriteLine("4. Sắp xếp danh sách theo tên");
            Console.WriteLine("5. Thêm người dùng");
            Console.WriteLine("6. Xóa người dùng");
            Console.WriteLine("7. Hiển thị danh sách");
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
                    NhapDanhSach();
                    break;
                case 2:
                    TimKiemTuanTu();
                    break;
                case 3:
                    TimKiemNhiPhan();
                    break;
                case 4:
                    SapXepTheoTen();
                    break;
                case 5:
                    ThemNguoiDung();
                    break;
                case 6:
                    XoaNguoiDung();
                    break;
                case 7:
                    HienThiDanhSach();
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
