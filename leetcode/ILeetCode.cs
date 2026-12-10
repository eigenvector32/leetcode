using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace leetcode
{
    internal interface ILeetCode
    {
        string Title { get; }
        void RunTask(StringBuilder output);

        public static bool VerifyUnordered<T>(T[] lhs, T[] rhs) where T : INumber<T>
        {
            if (lhs.Length != rhs.Length)
            {
                return false;
            }
            lhs.Sort();
            rhs.Sort();
            for (int i = 0; i < lhs.Length; i++)
            {
                if (lhs[i] != rhs[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
