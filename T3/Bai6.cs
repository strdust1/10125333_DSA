using System;
using System.Collections.Generic;

class KhachHang
{
    public string Ten { get; set; }
    public string ThoiGianDen { get; set; }
    public string LoaiDichVu { get; set; }

    public KhachHang(string ten, string thoiGianDen, string loaiDichVu)
    {
        Ten = ten;
        ThoiGianDen = thoiGianDen;
        LoaiDichVu = loaiDichVu;
    }

    public override string ToString()
    {
        return $"{Ten} (Đến: {ThoiGianDen}, DV: {LoaiDichVu})";
    }
}

class Bai6_HangDoiNganHang
{
    static Queue<KhachHang> hangDoi = new Queue<KhachHang>();

    static void HienThiTrangThai()
    {
        Console.WriteLine($"--- Trạng thái hàng đợi (Đang chờ: {hangDoi.Count} khách) ---");
        if (hangDoi.Count == 0)
        {
            Console.WriteLine("   [Không có khách chờ]");
        }
        else
        {
            int stt = 1;
            foreach (var kh in hangDoi)
            {
                Console.WriteLine($"   {stt++}. {kh}");
            }
        }
        Console.WriteLine("--------------------------------------------------\n");
    }

    static void KhachDen(KhachHang kh)
    {
        hangDoi.Enqueue(kh);
        Console.WriteLine($"+ Khách mới đến: {kh}");
        HienThiTrangThai();
    }

    static void PhucVuKhach()
    {
        if (hangDoi.Count == 0)
        {
            Console.WriteLine("! Nhân viên rảnh, hiện không có khách nào trong hàng đợi.\n");
            return;
        }
        KhachHang kh = hangDoi.Dequeue();
        Console.WriteLine($"-> Đang phục vụ khách: {kh}");
        HienThiTrangThai();
    }

    static void Main()
    {
        KhachDen(new KhachHang("Nguyễn Văn An", "08:05", "Mở tài khoản"));
        KhachDen(new KhachHang("Trần Thị Bình", "08:07", "Chuyển tiền"));
        KhachDen(new KhachHang("Lê Minh Châu", "08:10", "Vay vốn"));

        PhucVuKhach();
        KhachDen(new KhachHang("Phạm Quốc Đạt", "08:12", "Rút tiền"));
        PhucVuKhach(); 
        PhucVuKhach(); 
        PhucVuKhach(); 
        PhucVuKhach(); 
    }
}