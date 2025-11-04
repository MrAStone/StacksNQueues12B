namespace StacksNQueues12B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> myInts = new List<int>();
            for(int i = 0; i < 10; i++)
            {
                myInts.Add(i);
            }
            for(int i = 0; i < myInts.Count; i++)
            {
                Console.WriteLine(myInts[i]);
            }
            Console.WriteLine(myInts.Count);
            myInts.RemoveAt(4);
            myInts.Remove(5);
            Console.WriteLine(myInts.Count);
            
            Queue<int> q = new Queue<int>();
            q.Enqueue(5);
            Console.WriteLine(q.Count);
            Console.WriteLine(q.Peek());
            Console.WriteLine( q.Dequeue());
            Console.WriteLine(q.Count);

            Stack<string> s = new Stack<string>();
            s.Push("Hello");
            Console.WriteLine(s.Count);
            Console.WriteLine(s.Peek());
            Console.WriteLine(s.Pop());

        }
    }
}
