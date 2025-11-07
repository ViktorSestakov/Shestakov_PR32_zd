using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shestakov_PR33_zd1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 0;
            int k = 0;

            string vvod = Console.ReadLine();
            var input = vvod.Split(' ');

            n = Convert.ToInt32(input[0]);
            k = Convert.ToInt32(input[1]);

            if (1 <= k && k <= 100 && 0 <= n && n <= Math.Pow(10, 4))
            {
                Console.WriteLine(k / n);
            }
        }
    }
}
