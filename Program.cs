namespace Assignment12._2._1
{
    public class Node
    {
        public int val;
        public Node? next;

        public Node(int val)
        {
            this.val = val;
            this.next = null;
        }
    }

    public class Program
    {
        public static Node? RemoveValuesFromSingLinkList(Node? head, int target)
        {
            while (head != null && head.val == target)
            {
                head = head.next;
            }

            Node? current = head;
            while (current != null && current.next != null)
            {
                if (current.next.val == target)
                {
                    current.next = current.next.next;
                }
                else
                {
                    current = current.next;
                }
            }
            return head; 
        }

        static void Main(string[] args)
        {
            Node head = new Node(6);
            head.next = new Node(2);
            head.next.next = new Node(6);
            head.next.next.next = new Node(3);
            head.next.next.next.next = new Node(4);
            head.next.next.next.next.next = new Node(5);
            head.next.next.next.next.next.next = new Node(6);

            head = RemoveValuesFromSingLinkList(head, 6); 

            Node? current = head;
            while (current != null)
            {
                Console.Write(current.val + " ");
                current = current.next;
            }

        }
    }
}

