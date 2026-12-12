using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace leetcode
{
    internal class BinaryTreeNode<T> where T : IComparable<T>
    {
        public static BinaryTreeNode<T>? FromSpan(ReadOnlySpan<T> input)
        {
            if (input.Length == 0)
            {
                return null;
            }
            BinaryTreeNode<T> retVal = new BinaryTreeNode<T>(input[0]);
            for (int i = 1; i < input.Length; i++)
            {
                retVal.Push(input[i]);
            }
            return retVal;
        }

        public BinaryTreeNode(T value, BinaryTreeNode<T>? left = null, BinaryTreeNode<T>? right = null)
        {
            Value = value;
            Left = left;
            Right = right;
        }

        public T Value { get; set; }

        public BinaryTreeNode<T> Push(T newValue)
        {
            if (Value.CompareTo(newValue) >= 0)
            {
                if (Left == null)
                {
                    Left = new BinaryTreeNode<T>(newValue); ;
                    return Left;
                }
                else
                {
                    return Left.Push(newValue);
                }
            }
            else
            {
                if (Right == null)
                {
                    Right = new BinaryTreeNode<T>(newValue);
                    return Right;
                }
                else
                {
                    return Right.Push(newValue);
                }
            }
        }

        public BinaryTreeNode<T>? Left { get; set; }
        public BinaryTreeNode<T>? Right { get; set; }

        public int Count
        {
            get
            {
                int count = 1;
                if (Left != null)
                {
                    count += Left.Count;
                }
                if (Right != null)
                {
                    count += Right.Count;
                }
                return count;
            }
        }

        public T[] ToArrayBreadthFirst()
        {

            T[] retVal = new T[Count];
            int index = 0;
            Queue<BinaryTreeNode<T>> queue = new Queue<BinaryTreeNode<T>>();
            queue.Enqueue(this);
            while (queue.Count > 0)
            {
                AddToArrayBreadthFirst(retVal, ref index, queue);
            }
            return retVal;
        }

        protected static void AddToArrayBreadthFirst(T[] retVal, ref int index, Queue<BinaryTreeNode<T>> queue)
        {
            if (queue.Count == 0)
            {
                return;
            }
            BinaryTreeNode<T> node = queue.Dequeue();
            retVal[index] = node.Value;
            index++;
            if (node.Left != null)
            {
                queue.Enqueue(node.Left);
            }
            if (node.Right != null)
            {
                queue.Enqueue(node.Right);
            }
        }
    }

    // https://leetcode.com/problems/invert-binary-tree/
    internal class InvertBinaryTree : ILeetCode
    {
        public string Title
        {
            get { return "InvertBinaryTree"; }
        }

        public void RunTask(StringBuilder output)
        {
            BinaryTreeNode<int>? case1 = BinaryTreeNode<int>.FromSpan(new int[] { 4, 2, 7, 1, 3, 6, 9 });
            InvertTree<int>(case1!);
            int[] case1Output = case1!.ToArrayBreadthFirst();
            output.AppendLine((case1Output.SequenceEqual(new int[] { 4, 7, 2, 9, 6, 3, 1 }).ToString()));

            BinaryTreeNode<int>? case2 = BinaryTreeNode<int>.FromSpan(new int[] { 2, 1, 3 });
            InvertTree<int>(case2!);
            int[] case2Output = case2!.ToArrayBreadthFirst();
            output.AppendLine((case2Output.SequenceEqual(new int[] { 2, 3, 1 }).ToString()));

            BinaryTreeNode<int>? case3 = BinaryTreeNode<int>.FromSpan(new int[] {});
            output.AppendLine((case3 == null).ToString());
        }

        private void InvertTree<T>(BinaryTreeNode<T> node) where T : IComparable<T>
        {
            BinaryTreeNode<T>? swap = node.Left;
            node.Left = node.Right;
            node.Right = swap;
            if (node.Left != null)
            {
                InvertTree(node.Left);
            }
            if (node.Right != null)
            {
                InvertTree(node.Right);
            }
        }
    }
}
