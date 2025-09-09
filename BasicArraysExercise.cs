using System;
using System.Diagnostics.Eventing.Reader;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Globalization;
namespace Exercise
{
    public class Exercise
    {
        public static void Main(string[] args)

        {
        

            int[] numbers = new int[5];

            Console.Write("Enter first number:");
            numbers[0] = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number:");
            numbers[1] = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter third number:");
            numbers[2] = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter fourth number:");
            numbers[3] = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter fifth number:");
            numbers[4] = Convert.ToInt32(Console.ReadLine());


            Console.Write("The numbers you entered are: ");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"{numbers[i]} ");
            }
            Console.WriteLine();
            int sum = numbers[0] + numbers[1] + numbers[2] + numbers[3] + numbers[4];
            Console.WriteLine($"The sum is : {sum}");

            int largest = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > largest)
                {
                    largest = numbers[i];
                }
            }
            Console.WriteLine($"The largest number is : {largest} ");

            Console.ReadLine();
        }
    }
}

