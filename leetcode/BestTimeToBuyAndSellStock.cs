using System.Text;

namespace leetcode
{
    // https://leetcode.com/problems/best-time-to-buy-and-sell-stock/description/
    internal class BestTimeToBuyAndSellStock : ILeetCode
    {
        public string Title
        {
            get { return "BestTimeToBuyAndSellStock"; }
        }

        public void RunTask(StringBuilder output)
        {
            output.AppendLine((5 == RunCase(new int[] { 7, 1, 5, 3, 6, 4 })).ToString());
            output.AppendLine((0 == RunCase(new int[] { 7, 6, 4, 3, 1 })).ToString());

            // Better test case
            output.AppendLine((5 == RunCase(new int[] { 1, 1, 2, 3, 2, 1, 2, 3, 4, 5, 5, 6, 5, 4, 5, 1, 2, 4, 1 })).ToString());
        }

        private int RunCaseCrude(int[] prices)
        {
            if (prices.Length < 2)
            {
                return 0;
            }
            int maxDiff = 0;
            for (int i = 0; i < prices.Length; i++)
            {
                for (int j = i; j < prices.Length; j++)
                {
                    int diff = prices[j] - prices[i];
                    maxDiff = Math.Max(diff, maxDiff);
                }
            }
            return maxDiff;
        }

        private int RunCase(int[] prices)
        {
            if (prices.Length < 2)
            {
                return 0;
            }
            int maxDiff = 0;
            int previousMinPrice = prices[0];
            for (int i = 0; i < prices.Length; i++)
            {
                maxDiff = Math.Max(prices[i] - previousMinPrice, maxDiff);
                previousMinPrice = Math.Min(previousMinPrice, prices[i]);
            }
            return maxDiff;
        }
    }
}
