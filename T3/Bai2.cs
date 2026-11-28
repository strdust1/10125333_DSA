using System;
using System.Collections.Generic;

class Bai2
{
    static Stack<string> backStack = new Stack<string>();
    static Stack<string> forwardStack = new Stack<string>();
    static string trangHienTai = "home.com";
    static void TruyCap(string trangMoi)
    {
        backStack.Push(trangHienTai);
        trangHienTai = trangMoi;
        forwardStack.Clear();
        Console.WriteLine($"[Truy cập] Đang ở: {trangHienTai}");
    }

    static void Back()
    {
        if (backStack.Count == 0)
        {
            Console.WriteLine("[Back] Không thể quay lại!");
            return;
        }
        forwardStack.Push(trangHienTai);
        trangHienTai = backStack.Pop();
        Console.WriteLine($"[Back] Đang ở: {trangHienTai}");
    }
    static void Forward()
    {
        if (forwardStack.Count == 0)
        {
            Console.WriteLine("[Forward] Không thể chuyển tiếp!");
            return;
        }
        backStack.Push(trangHienTai);
        trangHienTai = forwardStack.Pop();
        Console.WriteLine($"[Forward] Đang ở: {trangHienTai}");
    }
    static void Main()
    {
        Console.WriteLine($"Bắt đầu tại: {trangHienTai}");
        TruyCap("google.com");
        TruyCap("youtube.com");
        TruyCap("github.com");

        Back(); 
        Back();   
        Forward(); 
        TruyCap("openai.com"); 
        Forward(); 
    }
}