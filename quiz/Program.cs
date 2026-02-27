namespace quiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Ask the user to enter a number, then print whether the number is even or odd.

            #region Even or Odd 
            Console.WriteLine("Enter a number:");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number % 2 == 0)
            {
                Console.WriteLine("The number is even.");
            }
            else
            {
                Console.WriteLine("The number is odd.");
            }
            #endregion

            //2. Create an array of 5 numbers, then print the sum of the numbers.
            #region sum of array
            int[] numbers = { 1, 2, 3, 4, 5 };
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            Console.WriteLine("The sum of the numbers is: " + sum);
            #endregion

            //3. Write a function that takes the user's name as input and prints "Hello, [User Name]".
            Console.WriteLine("please enter your name: ");
            string name = Console.ReadLine();
            sayHelloUser(name);


        }
        #region say hello function
        static void sayHelloUser(string name)
        {
            Console.WriteLine($"Hello, {name}");
        } 
        #endregion
    }
    } 
