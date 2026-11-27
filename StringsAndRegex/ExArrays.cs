using System;
using System.Collections.Generic;
using System.Text;

namespace StringsAndRegex
{
    internal class ExArrays
    {
        ////ex 1 - sum of elements in an array 
        //int sum = 0;
        ////read the capacity
        //Console.Write("Enter the capacity of the array:");
        //int n = int.Parse(Console.ReadLine());
        ////declare the array
        //int[] ints = new int[n];
        ////read the elements 
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write("array [{0}] = ", i);
        //    ints[i] = int.Parse(Console.ReadLine());
        //}
        ////iterate the array and calculate the sum 
        //for (int i = 0; i < n; i++)
        //{
        //    sum = sum + ints[i];
        //    // sum += ints[i]; 
        //}
        ////display the sum
        //Console.WriteLine("The sum of the elements in the array is: {0}", sum);

        //ex 2
        //Console.Write("Enter the number of integers: ");
        //int n = int.Parse(Console.ReadLine());
        //int[] ints = new int[n];
        //int[] even;
        //int[] odd;
        //// iterate array and read integers from user
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"array [{i}] = ");
        //    ints[i] = int.Parse(Console.ReadLine());
        //}
        //// iterate array and separate even and odd integers
        //int evenCount = 0;
        //int oddCount = 0;

        //for (int i = 0; i < n; i++)
        //{
        //    if (ints[i] % 2 == 0)
        //    {
        //        evenCount++;
        //    }
        //    else
        //    {
        //        oddCount++;
        //    }
        //}

        //even = new int[evenCount];
        //odd = new int[oddCount];

        //for (int i = 0, e = 0, o = 0; i < n; i++)
        //{
        //    if (ints[i] % 2 == 0)
        //    {
        //        even[e] = ints[i];
        //        e++;
        //    }
        //    else
        //    {
        //        odd[o] = ints[i];
        //        o++;
        //    }
        //}

        //// display even and odd integers
        //Console.WriteLine($"Even integers: {string.Join(", ", even)}");
        //Console.WriteLine($"Odd integers: {string.Join(", ", odd)}");
    }
}
