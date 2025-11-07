using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Shestakov_PR32_zd3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            if (1 <= n && n <= 30000)
            {
                string kolshar = Console.ReadLine();
                var input = kolshar.Split(' ');

                if ((2 * n) == input.Length)
                {
                    int[] temp = new int[2 * n];

                    for (int i = 0; i < input.Length; i++)
                    {
                        temp[i] = int.Parse(input[i]);
                    }

                    Array.Sort(temp);
                    Array.Reverse(temp);

                    int[] pos = new int[2 * n];

                    for (int i = 0; i < temp.Length; i++)
                    {
                        for (int j = 0; j < temp.Length; j++)
                        {
                            if (int.Parse(input[j]) == temp[i])
                            {
                                pos[i] = j + 1;
                                break;
                            }
                        }
                    }
                    foreach(var i in pos)
                    {
                        Console.WriteLine(i);
                    }
                }
            }
        }
    }
}
