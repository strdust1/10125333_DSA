using System;
using System.Collections.Generic;

class Bai4
{
    static void Main()
    {
        Queue<string> hangDoiIn = new Queue<string>();
        hangDoiIn.Enqueue("BaoCao_Thang11.pdf");
        hangDoiIn.Enqueue("Slide_ThuyetTrinh.pptx");
        hangDoiIn.Enqueue("HoaDon_01.docx");
        Console.WriteLine($"Đã thêm 3 tài liệu vào hàng đợi. Đang chờ: {hangDoiIn.Count} tài liệu.\n");
        while (hangDoiIn.Count > 0)
        {
            string taiLieu = hangDoiIn.Dequeue();
            Console.WriteLine($"Đang in: {taiLieu} | Còn lại: {hangDoiIn.Count} tài liệu");
        }
        Console.WriteLine("\nĐã in xong toàn bộ tài liệu!");
    }
}