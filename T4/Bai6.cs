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
    static Node FindNode(Node node, int value)
    {
        if (node == null)
            return null;

        if (node.Value == value)
            return node;

        Node found = FindNode(node.Left, value);
        if (found != null)
            return found;

        return FindNode(node.Right, value);
    }
    static int CountChildren(Node node)
    {
        if (node == null)
            return 0;

        int count = 0;
        if (node.Left != null)
            count++;

        if (node.Right != null)
            count++;

        return count;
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

        int value = 2;
        Node target = FindNode(root, value);

        if (target == null)
            Console.WriteLine("K tìm thấy nút có giá trị " + value);
        else
            Console.WriteLine("Số nút con trực tiếp của nút " + value + ": " + CountChildren(target));
    }
}
