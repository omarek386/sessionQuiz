namespace level2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Write a function that takes a list of numbers and returns the largest number.
            int[] test1 = { 1, 2, 3 ,0,22,52345,3,5};
            int largestNum = getLargestNum(test1);
            Console.WriteLine($"this is the largest num {largestNum}");

            //2. Write a program that asks the user to enter 5 numbers, then prints the square of each number if it is greater than 10
            #region asks user to enter 5 numbers
            Console.WriteLine("please enter 5 numbers :");
            //int[] test2 = default;
            int[] results = new int[5];
            for (int i = 0; i < 5; i++) {
                int number = int.Parse(Console.ReadLine());
                //test2[i] = number;  after typing akt4ft anha mlha4 lazma
                int powerVal= number > 10 ? (int)Math.Sqrt(number) : number;
                results[i] = powerVal;
            }
            Console.WriteLine(string.Join(", ", results));
            #endregion


            //3. Write a program that reads an array of 10 numbers and prints only the even numbers.
            #region check for even numbers
            int[] test3 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            foreach (int num in test3)
            {
                if (num % 2 == 0)
                {
                    Console.WriteLine(num);
                }
            }
            #endregion

            //4. Write a program that prints numbers from 1 to 50. For multiples of 3, print "Fizz", for multiples of 5 print "Buzz", and for multiples of both 3 and 5 print "FizzBuzz".
            #region FizzBuzz
            for (int i = 1; i <= 50; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }
            #endregion

        }

        static int getLargestNum(int[] nums)
        {
            int largestNum = 0;
            foreach (int num in nums)
            {
                if (num > largestNum) largestNum = num;
            }
            return largestNum;
        }
    }
}
