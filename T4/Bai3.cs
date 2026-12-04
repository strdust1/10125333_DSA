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
{S
    static void DisplayNodes(Node node)
    {
        if (node == null)
            return;

        DisplayNodes(node.Left);
        Console.Write(node.Value + " ");
        DisplayNodes(node.Right);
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

        Console.Write("Các giá trị trên cây: ");
        DisplayNodes(root);
        Console.WriteLine();
    }
}
