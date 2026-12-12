using System.Text;

namespace leetcode
{
    internal class LinkedListNode<T>
    {
        public static LinkedListNode<T>? FromArray(T[] input)
        {
            if (input.Length == 0)
            {
                return null;
            }
            LinkedListNode<T> head = new LinkedListNode<T>(input[0]);
            LinkedListNode<T> previous = head;
            for (int i = 1; i < input.Length; i++)
            {
                previous.Next = new LinkedListNode<T>(input[i]);
                previous = previous.Next;
            }
            return head;
        }

        public LinkedListNode(T data, LinkedListNode<T>? next = null)
        {
            Data = data;
            Next = next;
        }

        public LinkedListNode<T>? Next { get; set; }
        public T Data { get; set; }

        public T[] ToArray()
        {
            int count = ForwardCount;
            T[] retVal = new T[count];
            LinkedListNode<T>? current = this;
            int index = 0;
            while (current != null && index < count)
            {
                retVal[index] = current.Data;
                current = current.Next;
                index++;
            }
            return retVal;
        }

        public int ForwardCount
        {
            get
            {
                LinkedListNode<T>? current = this;
                int count = 0;
                while (current != null)
                {
                    count++;
                    current = current.Next;
                }
                return count;
            }
        }
    }


    // https://leetcode.com/problems/merge-two-sorted-lists/
    internal class MergeTwoSortedLists : ILeetCode
    {
        public string Title
        {
            get { return "MergeTwoSortedLists"; }
        }

        public void RunTask(StringBuilder output)
        {
            LinkedListNode<int>? case1 = RunCase(LinkedListNode<int>.FromArray(new int[] { 1, 2, 4 }), LinkedListNode<int>.FromArray(new int[] { 1, 3, 4 }));
            output.AppendLine((case1 != null && case1.ToArray().SequenceEqual(new int[] { 1, 1, 2, 3, 4, 4})).ToString());

            LinkedListNode<int>? case2 = RunCase(LinkedListNode<int>.FromArray(new int[0]), LinkedListNode<int>.FromArray(new int[0]));
            output.AppendLine((case2 == null).ToString());

            LinkedListNode<int>? case3 = RunCase(LinkedListNode<int>.FromArray(new int[] { }), LinkedListNode<int>.FromArray(new int[] { 0 }));
            output.AppendLine((case3 != null && case3.ToArray().SequenceEqual(new int[] { 0 })).ToString());
        }

        private LinkedListNode<T>? RunCase<T>(LinkedListNode<T>? lhs, LinkedListNode<T>? rhs) where T : IComparable<T>
        {
            LinkedListNode<T>? mergedHead = null;
            LinkedListNode<T>? mergedCurrent = null;
            LinkedListNode<T>? leftCurrent = lhs;
            LinkedListNode<T>? rightCurrent = rhs;
            while (leftCurrent != null || rightCurrent != null)
            {
                LinkedListNode<T>? nextNode = null;
                if (leftCurrent == null)
                {
                    nextNode = rightCurrent;
                    rightCurrent = rightCurrent!.Next;
                }
                else if (rightCurrent == null)
                {
                    nextNode = leftCurrent;
                    leftCurrent = leftCurrent.Next;
                }
                else
                {
                    if (leftCurrent.Data.CompareTo(rightCurrent.Data) <= 0)
                    {
                        nextNode = leftCurrent;
                        leftCurrent = leftCurrent.Next;
                    }
                    else
                    {
                        nextNode = rightCurrent;
                        rightCurrent = rightCurrent.Next;
                    }
                }
                if (nextNode == null)
                {
                    break;
                }
                if (mergedHead == null)
                {
                    mergedHead = nextNode;
                }
                if (mergedCurrent != null)
                {
                    mergedCurrent.Next = nextNode;
                }
                mergedCurrent = nextNode;
            }
            return mergedHead;
        }
    }
}
