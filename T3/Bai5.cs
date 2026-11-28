using System;
using System.Collections.Generic;
using System.Threading;

class GoiTin
{
    public int MaGoi { get; set; }
    public string NoiDung { get; set; }

    public GoiTin(int maGoi, string noiDung)
    {
        MaGoi = maGoi;
        NoiDung = noiDung;
    }
}

class Bai5_DuongTruyenDuLieu
{
    static void Main()
    {
        Queue<GoiTin> duongTruyen = new Queue<GoiTin>();
        Random rand = new Random();
        duongTruyen.Enqueue(new GoiTin(1, "SYN"));
        duongTruyen.Enqueue(new GoiTin(2, "GET /index.html"));
        duongTruyen.Enqueue(new GoiTin(3, "AUTH token=xyz"));
        duongTruyen.Enqueue(new GoiTin(4, "FIN"));

        Console.WriteLine("Bắt đầu truyền dữ liệu qua mạng...\n");

        while (duongTruyen.Count > 0)
        {
            GoiTin goi = duongTruyen.Dequeue();
            Thread.Sleep(200);
            bool biLoi = rand.Next(1, 101) <= 20;

            if (biLoi)
            {
                Console.WriteLine($"[CẢNH BÁO] Gói #{goi.MaGoi} ({goi.NoiDung}) bị lỗi đường truyền!");
            }
            else
            {
                Console.WriteLine($"[OK] Đã nhận gói #{goi.MaGoi}: {goi.NoiDung}");
            }
        }
        Console.WriteLine("\nHoàn tất phiên truyền dữ liệu.");
    }
}