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

            //1. 輸入
            //輸入形式變數轉換成距離
            
            //int dist1 = Math.Abs(z - x);
            //int dist2 = Math.Abs(z - y);

            //2. 處理
            int dist1 = x - z; //宣告整數變數 dist1 並指定初值為 x - z 表示x與z的距離
            int dist2 = y - z; //宣告整數變數 dist2 並指定初值為 y - z 表示x與z的距離
            
            if (dist1 < 0) dist1 = -dist1; // 若 dist1 小於 0，代表 x 在 z 左邊，將 dX 改成正值
            if (dist2 < 0) dist1 = -dist2; // 若 dist2 小於 0，代表 y 在 z 左邊，將 dX 改成正值

            //3. 輸出
            if (dist1 < dist2) //如果 dist1 小於 dist2，表示 x 比 y 更接近 z
            {
                Console.WriteLine(1); //回傳 1，表示 Person 1 先到達 Person 3
            }
            else if (dist1 > dist2) //否則如果 dist1 大於 dist2，表示 y 比 x 更接近 z
            {
                Console.WriteLine(2); //回傳 2，表示 Person 2 先到達 Person 3
            }
            else //否則表示 dX 等於 dY，表示 x 與 y 距離 z 相同
            {
                Console.WriteLine(0); //回傳 0，表示 Person 1 與 Person 2 會同時到達 Person 3
            }
        }
    }
}

