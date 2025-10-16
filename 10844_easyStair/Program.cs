using System;

namespace _10844_easyStair
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Int32 n = Int32.Parse(Console.ReadLine());
            Int64[][] dp = new Int64[n + 1][];
            Int32 mod = 1000000000;
            Int64 count = 0;

            for (Int32 i = 0; i <= n; i++)
                dp[i] = new Int64[10];
            
            dp[1][0] = 0;

            for (Int32 i = 1; i <= 9; i++)
                dp[1][i] = 1;

            for(Int32 i = 2; i <= n; i++)
            {
                dp[i][0] = dp[i - 1][1] % mod;
                for (Int32 j = 1; j <= 8; j++)
                    dp[i][j] = (Int64)(dp[i - 1][j - 1] + dp[i - 1][j + 1]) % mod;
                dp[i][9] = dp[i - 1][8] % mod;
            }

            for (Int32 i = 0; i <= 9; i++)
                count = (count + dp[n][i]) % mod;

            Console.WriteLine(count);
        }
    }
}
