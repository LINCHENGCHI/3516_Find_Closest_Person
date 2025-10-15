using System;

namespace _20251015
{
    class Program
    {
        static void Main(string[] args)
        {
            // 測試數據
            int x = 1;
            int y = 5;
            int z = 3;

            //int dist1 = Math.Abs(z - x);
            //int dist2 = Math.Abs(z - y);

            int dist1 = x - z;
            int dist2 = y - z;

            if (dist1 < 0) dist1 = -dist1;
            if (dist2 < 0) dist1 = -dist2;

            if (dist1 < dist2)
            {
                Console.WriteLine(1); 
            }
            else if (dist1 > dist2)
            {
                Console.WriteLine(2); 
            }
            else
            {
                Console.WriteLine(0); 
            }
        }
    }
}
