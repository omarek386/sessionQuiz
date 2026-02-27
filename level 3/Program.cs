using static System.Runtime.InteropServices.JavaScript.JSType;

namespace level_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Write a program that reads 5 numbers and calculates the sum and the average.
            calculateSumAndAverage(new int[] { 1, 2, 3, 4, 5 });

            //2. Write a function that checks if a string is a palindrome (reads the same forwards and backwards).

            //3. Write a program that reads an array of 10 numbers and prints the largest odd number. If there no odd number, print "No odd numbers".
            #region check largest oddNumber
            int[] numbers = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int largestOdd = int.MinValue;
            foreach (int num in numbers)
            {
                if (num % 2 != 0 && num > largestOdd)
                {
                    largestOdd = num;
                }
            }

            if (largestOdd == int.MinValue)
            {
                Console.WriteLine("No odd numbers");
            }
            else
            {
                Console.WriteLine($"The largest odd number is: {largestOdd}");
            }

        #endregion
             //4. Write a program that asks the user to enter a number and checks whether it is a prime number or not.
             checkIsPrime(29);
        }


        static void calculateSumAndAverage(int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
                sum += num;
            
            double average = (double)sum / numbers.Length;
            Console.WriteLine($"The sum is: {sum}");
            Console.WriteLine($"The average is: {average}");
        }

        static void checkIsPrime(int number)
        {
            if (number <= 1)
            {
                Console.WriteLine($"{number} is not a prime number.");
                return;
            }

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                {
                    Console.WriteLine($"{number} is not a prime number.");
                    return;
                }
            }

            Console.WriteLine($"{number} is a prime number.");
        }
       
    }

}
