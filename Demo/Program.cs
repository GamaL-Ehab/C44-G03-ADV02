using System.Collections;

namespace Demo
{
    internal class Program
    {
        public static int SumArrayList(ArrayList array)
        {
            int sum = 0;
            if(array is not null)
            {
                for (int i =0; i < array.Count; i++)
                {
                    if (array[i].GetType().Name == nameof(Int32))
                        sum+= (int?)array[i] ?? 0;
                }
            }
            return sum;
        }

        static void Main(string[] args)
        {
            #region Non Generic Collections

            #region ArrayList
            //ArrayList arrayList = new ArrayList(new int[] {5,2,3,6});
            ////object[] objects = new object[5];

            //arrayList.Add(1);
            //arrayList.Add("Ahmed");
            //arrayList.Add("Ali");
            //arrayList.Add(3);
            //arrayList.AddRange(new string[] {"Ahmed", "Hossam"});

            ////arrayList.Insert(2, 10);

            ////Console.WriteLine($"Capacity = {arrayList.Capacity}");
            ////Console.WriteLine($"Count = {arrayList.Count}");

            ////arrayList.TrimToSize();
            ////Console.WriteLine($"Capacity = {arrayList.Capacity}");
            ////Console.WriteLine($"Count = {arrayList.Count}");

            //////arrayList.Remove("Ahmed");
            //////arrayList.RemoveRange(0, 2);
            ////arrayList.RemoveAt(5);

            ////Console.WriteLine(arrayList[2]);

            ////foreach ( object i in arrayList )
            ////    Console.WriteLine(i); 

            ////if (arrayList.Contains("Ali2"))
            ////    Console.WriteLine("Exist");
            ////else 
            ////    Console.WriteLine("Does not Exist");

            //int result = SumArrayList(arrayList);
            //Console.WriteLine(result);
            #endregion

            #endregion


            #region Generic Collections

            #region List<T>
            //List<int> numbers = new List<int>();
            //numbers.Add(1);
            //numbers.Add(2);
            //numbers.Add(3);
            //numbers.AddRange([5,3,4]);

            //numbers.Insert(1, 100);

            //Console.WriteLine($"Capacity = {numbers.Capacity}");
            //Console.WriteLine($"Count = {numbers.Count}");

            //////numbers.TrimExcess();
            ////numbers.EnsureCapacity(10);

            //Console.WriteLine($"Capacity = {numbers.Capacity}");
            //Console.WriteLine($"Count = {numbers.Count}");

            //numbers.Remove(100);

            //foreach (int i in numbers)
            //    Console.WriteLine(i);
            #endregion

            #region LinkedList<T>
            //LinkedList<int> numbers = new LinkedList<int>();

            //LinkedListNode<int> firstNode = numbers.AddFirst(10);

            //numbers.AddFirst(20);

            //LinkedListNode<int> node = new LinkedListNode<int>(30);

            //numbers.AddLast(40);

            //LinkedListNode<int> node2 = new LinkedListNode<int>(50);
            //numbers.AddAfter(firstNode, node2);

            //////foreach (int i in numbers)
            //////    Console.WriteLine(i);

            ////Console.WriteLine(firstNode.ValueRef);

            #endregion

            #region Stack<T>
            // LIFO

            //Stack<int> stack = new Stack<int>();

            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);

            ////stack.Pop();
            ////stack.TryPop(out int result);
            ////Console.WriteLine(result);

            ////Console.WriteLine(stack.Peek());

            ////Console.WriteLine(stack.Count);

            ////////stack.Clear();
            //foreach (int item in stack)
            //    Console.WriteLine(item);

            #endregion

            #region Queue<T>
            // FIFo

            //Queue<int> queue = new Queue<int>();
            
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);

            //queue.Dequeue();

            //Console.WriteLine(queue.Count);

            //foreach (int i in queue)
            //    Console.WriteLine(i);

            //Console.WriteLine(queue.Peek());

            #endregion

            #endregion
        }
    }
}
