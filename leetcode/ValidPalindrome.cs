using System.Text;

namespace leetcode
{
    // https://leetcode.com/problems/valid-palindrome/description/
    internal class ValidPalindrome : ILeetCode
    {
        public string Title
        {
            get { return "ValidPalindrome"; }
        }

        public void RunTask(StringBuilder output)
        {
            output.AppendLine((true == RunCase("A man, a plan, a canal: Panama")).ToString());
            output.AppendLine((false == RunCase("race a car")).ToString());
            output.AppendLine((true == RunCase(" ")).ToString());
            output.AppendLine((true == RunCase("        ")).ToString());
        }

        private bool RunCase(string input)
        {
            if (input.Length == 0)
            {
                return false;
            }
            int left = 0;
            int right = input.Length - 1;
            while (left <= right)
            {
                char? leftChar = ValidateCharacter(input[left]);
                if (leftChar == null)
                {
                    left++;
                }
                char? rightChar = ValidateCharacter(input[right]);
                if (rightChar == null)
                {
                    right--;
                }
                if (leftChar == null || rightChar == null)
                {
                    continue;
                }
                if (leftChar != rightChar)
                {
                    return false;
                }

                left++;
                right--;
            }
            return true;
        }

        private char? ValidateCharacter(char input)
        {
            if(!char.IsAsciiLetterOrDigit(input))
            {
                return null;
            }
            return char.ToLower(input);
        }
    }
}
