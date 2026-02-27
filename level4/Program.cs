namespace level4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.Write a program that reads 10 numbers and prints:
            // -The largest number
            // -The smallest number
            // -The sum
            // - The average
            //Do this without using built-in array functions like Max or Min
            getNumbersStatus(new int[] {1,4,6,7,345,7456,-33,435});

            Console.WriteLine("-----------------------------------------");
            //2.Write a function that takes an array of numbers and returns a new array containing only the even numbers.
            extractEvenNumbers(new int[] {1,2,3,4,5,6,7,8,9,10,0});

            //3. Write a program that reads 5 names and prints the longest name
            extractThelongestName(["omar khalifa","omar ffffffffffffffffffff","omar"]);
        }

        static void getNumbersStatus (int[] numbers)
        {
            int largestNumber = int.MinValue;
            int smallestNumber = int.MaxValue;
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
                if (largestNumber < num ) largestNumber = num;
                if (smallestNumber > num ) smallestNumber = num;
            }
            double avr = sum / numbers.Length;
            Console.WriteLine($"the largest number is : {largestNumber}\nthe smallest number is : {smallestNumber}\n the sum is : {sum}\n the average is : {avr}");
        }


            static int[] extractEvenNumbers(int[] numbers)
            {

                var result = new List<int>();
                foreach (int num in numbers)
                {
                    if (num % 2 == 0) 
                        result.Add(num); 
                }
                Console.WriteLine(string.Join(",", result));
                return result.ToArray();
            }

        static void extractThelongestName (List<string> names)
        {
           string longestName = names.First() ;

            foreach(string name in names)
            {
                if (longestName.Length < name.Length) longestName = name ;

            }
            Console.WriteLine(longestName);

        }
    }
}
