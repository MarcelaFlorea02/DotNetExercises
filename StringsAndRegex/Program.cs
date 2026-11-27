using System.Text.RegularExpressions;

namespace StringsAndRegex
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ex 1 - strings 
            //Console.WriteLine(MixTwoStrings("good one", "111"));
            Console.WriteLine(AlmostOnlyLetters("She is nice."));
            Console.WriteLine(AlmostOnlyLetters("true 222."));
        }


        static bool AlmostOnlyLetters(string input)
        {
            return Regex.IsMatch(input, @"^[a-zA-z ]+\.$");
        }

        static string MixTwoStrings(string str1, string str2)
        {
            string result = "";
            int maxLength = Math.Max(str1.Length, str2.Length);

            for (int i = 0; i < maxLength; i++)
            {
                if (i < str1.Length)
                {
                    result = result + str1[i];
                }

                if (i < str2.Length)
                {
                    result = result + str2[i];
                }
            }
            return result;
        }


    }
}
