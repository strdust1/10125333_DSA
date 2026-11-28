using System;
using System.Collections.Generic;

class StackFrame
{
    public string TenHam { get; set; }
    public string ThongTin { get; set; }

    public StackFrame(string tenHam, string thongTin)
    {
        TenHam = tenHam;
        ThongTin = thongTin;
    }

    public override string ToString()
    {
        return $"{TenHam} ({ThongTin})";
    }
}

class Bai3_FunctionCallStack
{
    static Stack<StackFrame> callStack = new Stack<StackFrame>();

    static void InStack()
    {
        Console.WriteLine("   Call Stack hiện tại (từ đỉnh xuống đáy):");
        if (callStack.Count == 0)
        {
            Console.WriteLine("   [Trống]");
            return;
        }
        foreach (var frame in callStack)
        {
            Console.WriteLine($"   -> {frame}");
        }
    }

    static void GoiHam(string tenHam, string thongTin)
    {
        callStack.Push(new StackFrame(tenHam, thongTin));
        Console.WriteLine($">> Gọi hàm: {tenHam} | {thongTin}");
        InStack();
    }

    static void TraVeHam(string ketQua)
    {
        if (callStack.Count == 0)
        {
            Console.WriteLine("<< Không có hàm nào đang chạy để trả về!");
            return;
        }
        StackFrame frame = callStack.Pop();
        Console.WriteLine($"<< Hàm {frame.TenHam} kết thúc, trả về: {ketQua}");
        InStack();
    }

    static void Main()
    {
        GoiHam("Main", "args = []");
        GoiHam("TinhTong", "a = 5, b = 3");
        GoiHam("CongHaiSo", "x = 5, y = 3");
        TraVeHam("8");
        TraVeHam("8"); 
        TraVeHam("0"); 
    }
}