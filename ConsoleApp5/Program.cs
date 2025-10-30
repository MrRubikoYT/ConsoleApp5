using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] arr = new int[5, 5];
            Random random = new Random();

            Console.WriteLine("Вводим значение матрицы:");

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    arr[i, j] = random.Next(0, 100);
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.ReadKey();

            ///////////////////////////////////////////////
            Console.WriteLine();

            int StolbecSum = 0;

            for (int i = 0;i < 5; i++)
            {
                StolbecSum += arr[i, 0];
            }
            Console.WriteLine("Сумма 1 столбца масива = " + StolbecSum);
            Console.ReadKey();

            StolbecSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StolbecSum += arr[i, 1];
            }
            Console.WriteLine("Сумма 2 столбца масива = " + StolbecSum);
            Console.ReadKey();

            StolbecSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StolbecSum += arr[i, 2];
            }
            Console.WriteLine("Сумма 3 столбца масива = " + StolbecSum);
            Console.ReadKey();

            StolbecSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StolbecSum += arr[i, 3];
            }
            Console.WriteLine("Сумма 4 столбца масива = " + StolbecSum);
            Console.ReadKey();

            StolbecSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StolbecSum += arr[i, 4];
            }
            Console.WriteLine("Сумма 5 столбца масива = " + StolbecSum);
            Console.ReadKey();

            Console.WriteLine();
            /////////////////////////////////////////

            int StrokaSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StrokaSum += arr[0, i];
            }
            Console.WriteLine("Сумма 1 строки масива = " + StrokaSum);
            Console.ReadKey();

            StrokaSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StrokaSum += arr[1, i];
            }
            Console.WriteLine("Сумма 2 строки масива = " + StrokaSum);
            Console.ReadKey();

            StrokaSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StrokaSum += arr[2, i];
            }
            Console.WriteLine("Сумма 3 строки масива = " + StrokaSum);
            Console.ReadKey();

            StrokaSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StrokaSum += arr[3, i];
            }
            Console.WriteLine("Сумма 4 строки масива = " + StrokaSum);
            Console.ReadKey();

            StrokaSum = 0;

            for (int i = 0; i < 5; i++)
            {
                StrokaSum += arr[4, i];
            }
            Console.WriteLine("Сумма 5 строки масива = " + StrokaSum);
            Console.ReadKey();
            Console.WriteLine();
            ////////////////////////////////////////////

            int MassSum = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    MassSum += arr[i, j];
                }
                
            }
            Console.WriteLine("Сумма всех элементов массива = " + MassSum);
            Console.ReadKey();
        }
    }
}
