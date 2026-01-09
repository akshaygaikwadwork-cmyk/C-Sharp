using System.Text.RegularExpressions;

namespace GetTimeDiff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime date1 = Convert.ToDateTime("2024-06-03 20:01:20.135");
            DateTime date2 = Convert.ToDateTime("2024-06-04 23:31:22.137");

            TimeSpan ts = date1 - date2;
            double millSconds = ts.TotalMilliseconds;
            millSconds = Math.Abs(millSconds);
            TimeSpan interval =
               TimeSpan.FromMilliseconds(millSconds);

            int TotalHH = 0;

            int dayCount = interval.Days;

            for (int i = 0; i <= dayCount; i++)
            {
                TotalHH = i * 24;
            }

            string answer = string.Format("{0:D2}h:{1:D2}m:{2:D2}s:{3:D3}ms",
                        TotalHH == 0 ? interval.Hours : TotalHH + interval.Hours,
                        interval.Minutes,
                        interval.Seconds,
                        interval.Milliseconds);

            Console.WriteLine(answer);
        }
    }
}
