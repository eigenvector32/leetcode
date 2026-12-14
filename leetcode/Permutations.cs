using System.ComponentModel;
using System.Text;

namespace leetcode
{
    internal class Permutations : ILeetCode
    {
        public string Title
        {
            get { return "Permutations"; }
        }

        public void RunTask(StringBuilder output)
        {
            // GeneratePermutations(new int[] { 0, 1, 2, 3 });

            GeneratePermutations(new int[] { 1, 2, 3 });
            GeneratePermutations(new int[] { 0, 1 });
            GeneratePermutations(new int[] { 1 });
        }

        private int[][] GeneratePermutations(int[] input)
        {
            int outputSize = IntegerFactorial(input.Length);
            int[][] output = new int[outputSize][];
            for (int i = 0; i < outputSize; i++)
            {
                output[i] = new int[input.Length];
            }

            int outputIndex = 0;
            GenerateNextDigit(output, ref outputIndex, 0, input);

            return output;
        }

        private void GenerateNextDigit(int[][] output, ref int outputIndex, int digit, int[] input)
        {
            for (int i = 0; i < input.Length; i++)
            {
                if (outputIndex == output.Length)
                {
                    return;
                }
                bool found = false;
                for (int j = 0; j < digit; j++)
                {
                    if (output[outputIndex][j] == input[i])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    output[outputIndex][digit] = input[i];
                    if (digit < output[outputIndex].Length - 1)
                    {
                        GenerateNextDigit(output, ref outputIndex, digit + 1, input);
                    }
                    else
                    {
                        outputIndex++;
                        if (outputIndex < output.Length)
                        {
                            // copy previous row to start off next
                            for (int k = 0; k < input.Length; k++)
                            {
                                output[outputIndex][k] = output[outputIndex - 1][k];
                            }
                        }
                    }
                }

            }
        }

        private int IntegerFactorial(int input)
        {
            if (input == 0 || input == 1)
            {
                return 1;
            }
            int retVal = 1;
            for (int i = 2; i <= input; i++)
            {
                retVal *= i;
            }
            return retVal;
        }
    }
}
