using System;
using System.Collections;
using System.Transactions;

namespace Assignment
{
    internal class Program
    {
        public static Stack<T> ReverseQueueUsingStack<T>(Queue<T> values)
        {
            Stack<T> reversed = new Stack<T>();

            foreach (T num in values)
            {
                reversed.Push(num);
            }

            return reversed;
        }

        public static bool IsBalanced(string str)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in str)
            {
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    stack.Push(ch);
                }
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    if (stack.Count == 0)
                        return false;

                    char top = stack.Pop();

                    if (!IsMatching(top, ch))
                        return false;
                }
            }

            return stack.Count == 0;
        }

        public static bool IsMatching(char open, char close)
        {
            return (open == '(' && close == ')') ||
                   (open == '{' && close == '}') ||
                   (open == '[' && close == ']');
        }

        public static List<T> RemoveDuplicates<T>(T[] arr)
        {
            List<T> seen = new List<T>();
            List<T> uniqueList = new List<T>();

            foreach (T num in arr)
            {
                if (!seen.Contains(num))
                {
                    seen.Add(num);
                    uniqueList.Add(num);
                }
            }

            return uniqueList;
        }

        public static ArrayList RemoveOddNumbers(ArrayList array)
        {
            ArrayList result = new ArrayList();

            if (array != null)
            {
                foreach (var num in array)
                {
                    if ((int)num % 2 == 0)
                        result.Add(num);
                }
            }

            return result;
        }

        public static void PushNumbers(Stack<int> stack, int[] numbers)
        {
            foreach (int number in numbers)
            {
                stack.Push(number);
            }
        }

        public static void SearchInStack(Stack<int> originalStack, int target)
        {
            Stack<int> tempStack = new Stack<int>(originalStack);

            int count = 0;
            bool found = false;

            while (tempStack.Count > 0)
            {
                int current = tempStack.Pop();
                count++;

                if (current == target)
                {
                    found = true;
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Target was not found");
            }
        }

        public static List<int> GetIntersection(int[] arr1, int[] arr2)
        {
            List<int> result = new List<int>();

            Array.Sort(arr1);
            Array.Sort(arr2);

            int i = 0, j = 0;

            while (i < arr1.Length && j < arr2.Length)
            {
                if (arr1[i] == arr2[j])
                {
                    result.Add(arr1[i]);
                    i++;
                    j++;
                }
                else if (arr1[i] < arr2[j])
                {
                    i++;
                }
                else
                {
                    j++;
                }
            }

            return result;
        }

        public static void FindSublistWithSum(ArrayList numbers, int target)
        {
            int start = 0;
            int currentSum = 0;

            for (int end = 0; end < numbers.Count; end++)
            {
                currentSum += (int)numbers[end];

                while (currentSum > target && start < end)
                {
                    currentSum -= (int)numbers[start];
                    start++;
                }

                if (currentSum == target)
                {
                    Console.Write("[");
                    for (int i = start; i <= end; i++)
                    {
                        Console.Write(numbers[i]);
                        if (i != end) Console.Write(", ");
                    }
                    Console.WriteLine("]");
                    return;
                }

            }
                Console.WriteLine("No sublist found with the given sum.");
        }

        public static void ReverseFirstK(Queue<int> queue, int K)
        {
            if (queue == null || K <= 0 || K > queue.Count)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < K; i++)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            int remaining = queue.Count - K;
            for (int i = 0; i < remaining; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }

        static void Main(string[] args)
        {
            #region Q1
            //int N, Q, num;
            ////Getting Array Size
            //Console.WriteLine("Enter Array Size: ");
            //while (!int.TryParse(Console.ReadLine(), out N))
            //{
            //    Console.WriteLine("Enter Valid Array Size: ");
            //}

            //int[] numbers = new int[N];

            //// Getting Array Elements
            //for (int i = 0; i < N; i++)
            //{
            //    Console.WriteLine($"Enter number {i + 1}: ");
            //    while (!int.TryParse(Console.ReadLine(), out num))
            //    {
            //        Console.WriteLine("Enter Valid Number: ");
            //    }

            //    numbers[i] = num;
            //}

            ////Printing the Array
            //Console.Write("Your Array = ");
            //Console.Write('[');
            //foreach (int i in numbers)
            //    Console.Write($"{i},");
            //Console.WriteLine(']');

            ////Getting Number Of Quries
            //Console.WriteLine("Enter Number of Quries: ");
            //while (!int.TryParse(Console.ReadLine(), out Q))
            //{
            //    Console.WriteLine("Enter a Valid Number: ");
            //}

            ////Checking The Entered Number
            //for (int i = 0; i < Q; i++)
            //{
            //    Console.WriteLine($"Enter number {i + 1}: ");
            //    while (!int.TryParse(Console.ReadLine(), out num))
            //    {
            //        Console.WriteLine("Enter Valid Number: ");
            //    }

            //    int counter = 0;
            //    for (int j = 0; j < numbers.Length; j++)
            //    {
            //        if (num < numbers[j])
            //            counter++;
            //    }
            //    Console.WriteLine($"Numbers Greater Than {num} are {counter} numbers.");
            //}

            #endregion

            #region Q2
            //int N, num;
            //bool isPalindrome = false;

            ////Getting Array Size
            //Console.WriteLine("Enter Array Size: ");
            //while (!int.TryParse(Console.ReadLine(), out N))
            //{
            //    Console.WriteLine("Enter Valid Array Size: ");
            //}

            //int[] numbers = new int[N];

            //// Getting Array Elements
            //for (int i = 0; i < N; i++)
            //{
            //    Console.WriteLine($"Enter number {i + 1}: ");
            //    while (!int.TryParse(Console.ReadLine(), out num))
            //    {
            //        Console.WriteLine("Enter Valid Number: ");
            //    }

            //    numbers[i] = num;
            //}

            ////Printing the Array
            //Console.Write("Your Array = ");
            //Console.Write('[');
            //foreach (int i in numbers)
            //    Console.Write($"{i},");
            //Console.WriteLine(']');

            ////Checking if Palindrome
            //int last = N - 1;
            //for (int i = 0; i < N; i++)
            //{
            //    if (numbers[i] == numbers[last])
            //        isPalindrome = true;
            //    else
            //        isPalindrome = false;

            //    last--; 
            //}

            //if (isPalindrome)
            //    Console.WriteLine("Palindrome");
            //else
            //    Console.WriteLine("Not Palindrome");
            #endregion

            #region Q3
            //Queue<int> numbers = new Queue<int>();
            //numbers.Enqueue(1);
            //numbers.Enqueue(2);
            //numbers.Enqueue(3);
            //numbers.Enqueue(4);
            //numbers.Enqueue(5);

            //foreach (int num in numbers)
            //{
            //    Console.Write($"{num}, ");
            //}

            //Console.WriteLine();
            //Console.WriteLine("====== Reversed ======");
            //Stack<int> reversed = ReverseQueueUsingStack(numbers);

            //foreach (int num in reversed)
            //{
            //    Console.Write($"{num}, ");
            //}
            #endregion

            #region Q4
            //Console.WriteLine("Enter Parenthess: ");
            //string input = Console.ReadLine();

            //if (IsBalanced(input))
            //{
            //    Console.WriteLine("Balanced");
            //}
            //else
            //{
            //    Console.WriteLine("Not Balanced");
            //}
            #endregion

            #region Q5
            //int N, num;
            ////Getting Array Size
            //Console.WriteLine("Enter Array Size: ");
            //while (!int.TryParse(Console.ReadLine(), out N))
            //{
            //    Console.WriteLine("Enter Valid Array Size: ");
            //}

            //int[] numbers = new int[N];

            //// Getting Array Elements
            //for (int i = 0; i < N; i++)
            //{
            //    Console.WriteLine($"Enter number {i + 1}: ");
            //    while (!int.TryParse(Console.ReadLine(), out num))
            //    {
            //        Console.WriteLine("Enter Valid Number: ");
            //    }

            //    numbers[i] = num;
            //}

            ////Printing the Array
            //Console.Write("Your Array = ");
            //Console.Write('[');
            //foreach (int i in numbers)
            //    Console.Write($"{i},");
            //Console.WriteLine(']');


            ////Printing the Array after Removing Duplicates
            //List<int> removedDuplicates = RemoveDuplicates(numbers);
            //Console.Write("Array After Removing Duplicates = ");
            //Console.Write('[');
            //foreach (int i in removedDuplicates)
            //    Console.Write($"{i},");
            //Console.WriteLine(']');
            #endregion

            #region Q6
            //int size;
            //ArrayList numbers = new ArrayList();
            //Console.WriteLine("Enter the Array Size: ");
            //while (!int.TryParse(Console.ReadLine(), out size))
            //    Console.WriteLine("Enter Valid Size: ");

            //for (int i = 0; i < size; i++)
            //{
            //    int num;
            //    Console.WriteLine($"Enter Element Number {i+1}: ");
            //    while (!int.TryParse(Console.ReadLine(), out num))
            //        Console.WriteLine("Enter Valid Number: ");

            //    numbers.Add(num);
            //}

            //Console.WriteLine("==== After Removing Odd Numbers ====");
            //ArrayList result = RemoveOddNumbers(numbers);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q7
            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //foreach (var item in queue)
            //    Console.WriteLine(item);
            #endregion

            #region Q8
            //int target;
            //Stack<int> stack = new Stack<int>();

            //PushNumbers(stack, new int[] { 10, 20, 30, 40, 50, 60 });

            //Console.Write("Enter the target number to search: ");
            //while (!int.TryParse(Console.ReadLine(), out target))
            //    Console.WriteLine("Enter Valid Number: ");


            //SearchInStack(stack, target);
            #endregion

            #region Q9
            //int n1, n2, num;
            //Console.WriteLine("Enter The First Array Size: ");
            //while(!int.TryParse(Console.ReadLine(), out n1))
            //    Console.WriteLine("Enter Valid Size: ");

            //int[] array1 = new int[n1];

            //for(int i = 0; i < n1; i++)
            //{
            //    Console.WriteLine($"Enter Element Number {i+1}: ");
            //    while(!int.TryParse(Console.ReadLine(), out num))
            //        Console.WriteLine("Enter Valid Number: ");

            //    array1[i] = num;
            //}

            //Console.WriteLine("Enter The Second Array Size: ");
            //while(!int.TryParse(Console.ReadLine(), out n2))
            //    Console.WriteLine("Enter Valid Size: ");

            //int[] array2 = new int[n2];

            //for (int i = 0; i < n2; i++)
            //{
            //    Console.WriteLine($"Enter Element Number {i + 1}: ");
            //    while (!int.TryParse(Console.ReadLine(), out num))
            //        Console.WriteLine("Enter Valid Number: ");

            //    array2[i] = num;
            //}

            //List<int> result = GetIntersection(array1, array2);

            //Console.Write("[");
            //Console.Write(string.Join(",", result));
            //Console.WriteLine("]");
            #endregion

            #region Q10
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 7, 5 };

            //int target = 12;

            //FindSublistWithSum(numbers, target);
            #endregion

            #region Q11
            //Queue<int> queue = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });

            //int K = 3;

            //ReverseFirstK(queue, K);

            //Console.Write("[");
            //Console.Write(string.Join(", ", queue));
            //Console.WriteLine("]");
            #endregion

        }
    }
}

