using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shestakov_PR33_zd2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            if (1 <= n && n <= 20)
            {
                string[] mas = new string[n];

                for (int i = 0; i < mas.Length; i++)
                {
                    mas[i] = Console.ReadLine();
                    string temp = string.Concat(mas[i].Reverse());

                    if (mas[i].ToLower() == temp.ToLower())
                    {
                        Console.WriteLine("YES");
                    }
                    else
                    {
                        Console.WriteLine("NO");
                    }
                }
            }

        }
    }
}
