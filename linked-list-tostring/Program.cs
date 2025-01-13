public class Node {
    public int Data { get; private set; }
    public Node Next { get; private set; }

    public Node(int data, Node next = null) {
        Data = data;
        Next = next;
    }
}

internal class Program
{
    public static void Main(string[] args)
    {
        string Stringify(Node list)
        {
            var result = "";
            // Write your code here
            while (list != null)
            {
                result += list.Data.ToString() + " -> ";
                list = list.Next;
            }
            return result + "null";
        }
        Console.WriteLine(Stringify(new Node(1, new Node(2, new Node(3)))));
    }
}
