using System;
using System.Collections.Generic;
using System.Text;

namespace leetcode
{
    // https://leetcode.com/problems/valid-anagram/
    internal class ValidAnagram : ILeetCode
    {
        public string Title
        {
            get { return "ValidAnagram"; }
        }

        public void RunTask(StringBuilder output)
        {
            output.AppendLine((true == IsAnagram("anagram", "nagaram")).ToString());
            output.AppendLine((false == IsAnagram("rat", "car")).ToString());
        }

        public bool IsAnagram(string lhs,string rhs)
        {
            if(lhs.Length != rhs.Length)
            {
                return false;
            }
            Dictionary<char, int> count = new Dictionary<char, int>();
            for(int i=0;i<lhs.Length;i++)
            {
                if (count.ContainsKey(lhs[i]))
                {
                    count[lhs[i]] += 1;
                }
                else
                {
                    count.Add(lhs[i], 1);
                }
                if (count.ContainsKey(rhs[i]))
                {
                    count[rhs[i]] -= 1;
                }
                else
                {
                    count.Add(rhs[i], -1);
                }
            }
            foreach(char key in count.Keys)
            {
                if (count[key] != 0)
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsAnagramCrude(string lhs, string rhs)
        {
            if(lhs.Length != rhs.Length)
            {
                return false;
            }
            List<char> lhsList = lhs.ToList<char>();
            lhsList.Sort();
            List<char> rhsList = rhs.ToList<char>();
            rhsList.Sort();
            for (int i = 0; i < lhsList.Count; i++)
            {
                if (lhsList[i] != rhsList[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
