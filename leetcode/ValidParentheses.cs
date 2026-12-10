
using System.Text;

namespace leetcode
{
    // https://leetcode.com/problems/valid-parentheses/description/
    internal class ValidParentheses : ILeetCode
    {
        public string Title
        {
            get { return "ValidParentheses"; }
        }

        public void RunTask(StringBuilder output)
        {
            output.AppendLine((RunCase("()") == true).ToString());
            output.AppendLine((RunCase("()[]{}") == true).ToString());
            output.AppendLine((RunCase("(]") == false).ToString());
            output.AppendLine((RunCase("([])") == true).ToString());
            output.AppendLine((RunCase("([)]") == false).ToString());
        }

        private bool RunCase(string input)
        {
            Stack<char> scopeStack = new Stack<char>();
            for (int i = 0; i < input.Length; i++)
            {
                switch (input[i])
                {
                    case '(':
                        scopeStack.Push('(');
                        break;
                    case ')':
                        if(scopeStack.Pop() != '(')
                        {
                            return false;
                        }
                        break;
                    case '[':
                        scopeStack.Push('[');
                        break;
                    case ']':
                        if (scopeStack.Pop() != '[')
                        {
                            return false;
                        }
                        break;
                    case '{':
                        scopeStack.Push('{');
                        break;
                    case '}':
                        if (scopeStack.Pop() != '{')
                        {
                            return false;
                        }
                        break;
                    default:
                        throw new ArgumentException("Input contains invalid characterrs");
                }
            }
            if(scopeStack.Count != 0)
            {
                return false;
            }
            return true;
        }
    }
}
