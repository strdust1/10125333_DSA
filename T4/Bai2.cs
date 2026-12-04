using System;

public class Node
{
    public int Value;
    public Node Left;
    public Node Right;

    public Node(int value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

public class Program
{
    static int SumNodes(Node node)
    {
        if (node == null)
            return 0;

        return node.Value + SumNodes(node.Left) + SumNodes(node.Right);
    }

    public static void Main()
    {
        Node root = new Node(1);
        root.Left = new Node(2);
        root.Right = new Node(3);
        root.Left.Left = new Node(4);
        root.Left.Right = new Node(5);
        root.Right.Left = new Node(6);
        root.Right.Right = new Node(7);

        Console.WriteLine("Tổng giá trị các nút: " + SumNodes(root));
    }
}
