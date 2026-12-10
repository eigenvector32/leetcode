using System.Text;

namespace leetcode
{
    // https://leetcode.com/problems/two-sum/description/
    internal class TwoSum : ILeetCode
    {
        public string Title
        {
            get { return "TwoSum"; }
        }

        public void RunTask(StringBuilder output)
        {
            output.AppendLine(ILeetCode.VerifyUnordered<int>(RunCase(new int[] { 2, 7, 11, 15 }, 9), new int[] { 0, 1 }).ToString());
            output.AppendLine(ILeetCode.VerifyUnordered<int>(RunCase(new int[] { 3, 2, 4 }, 6), new int[] { 1, 2 }).ToString());
            output.AppendLine(ILeetCode.VerifyUnordered<int>(RunCase(new int[] { 3, 3 }, 6), new int[] { 0, 1 }).ToString());
        }

        private int[] RunCase(int[] nums, int target)
        {
            for (int i = 0; i < nums.Length - 1; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            return new int[] { 0 };
        }
    }
}
