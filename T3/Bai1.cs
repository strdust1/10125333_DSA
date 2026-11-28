using System;
using System.Collections.Generic;

class Bai1
{
    static bool KiemTraBieuThuc(string bieuThuc)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in bieuThuc)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (stack.Count == 0)
                    return false; 

                char dinh = stack.Pop();
                if ((c == ')' && dinh != '(') ||
                    (c == ']' && dinh != '[') ||
                    (c == '}' && dinh != '{'))
                {
                }
            }
        }

        return stack.Count == 0;
    }

    static void Main()
    {
        string[] tests = { "{[()()]}", "([)]", "((a + b) * [c - d])", "(()" };

        foreach (string expr in tests)
        {
            bool hopLe = KiemTraBieuThuc(expr);
            Console.WriteLine($"{expr}  -->  {(hopLe ? "Hợp lệ" : "Không hợp lệ")}");
        }
    }
}