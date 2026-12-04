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
    static void Preorder(Node node)
    {
        if (node == null)
            return;

        Console.Write(node.Value + " ");
        Preorder(node.Left);
        Preorder(node.Right);
    }
    static void Inorder(Node node)
    {
        if (node == null)
            return;

        Inorder(node.Left);
        Console.Write(node.Value + " ");
        Inorder(node.Right);
    }
    static void Postorder(Node node)
    {
        if (node == null)
            return;

        Postorder(node.Left);
        Postorder(node.Right);
        Console.Write(node.Value + " ");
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

        Console.Write("Duyệt tiền tự: ");
        Preorder(root);
        Console.WriteLine();

        Console.Write("Duyệt trung tự: ");
        Inorder(root);
        Console.WriteLine();

        Console.Write("Duyệt hậu tự: ");
        Postorder(root);
        Console.WriteLine();
    }
}
