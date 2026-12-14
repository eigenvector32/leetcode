using System.Diagnostics;
using System.Text;

namespace leetcode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<ILeetCode> tasks = new List<ILeetCode> { new TwoSum(), new ValidParentheses(), new MergeTwoSortedLists(), new BestTimeToBuyAndSellStock(), new ValidPalindrome(), new InvertBinaryTree(), new ValidAnagram(), new Permutations() };
            StringBuilder output = new StringBuilder();

            foreach (ILeetCode task in tasks)
            {
                RunTask(task, output);
            }

            Console.Write(output.ToString());
        }

        static void RunTask(ILeetCode task, StringBuilder output, int runs = 100)
        {
            long[] times = new long[runs];
            for (int i = 0; i < times.Length; i++)
            {
                times[i] = 0;
            }

            output.AppendLine(string.Format("===== Starting task {0} =====", task.Title));
            Stopwatch stopwatch = new Stopwatch();
            for (int i = 0; i < runs; i++)
            {
                stopwatch.Restart();
                task.RunTask(output);
                stopwatch.Stop();
                times[i] = stopwatch.ElapsedTicks;
                output.AppendLine(string.Format("{0} run {1} took {2} ticks", task.Title, i, times[i]));
            }

            double average = times.Average();
            output.AppendLine(string.Format("~~~~~ Finished task {0} with average time {1} ~~~~~", task.Title, average));
        }
    }
}
