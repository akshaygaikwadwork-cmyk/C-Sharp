using System.Transactions;

namespace reverseString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Reverse string
            //=>
            //string name = "akshay";

            //string tempName = "";

            //for (int i = name.Length - 1; i >= 0; i--)
            //{
            //    tempName = tempName + name[i];
            //}
            //Console.WriteLine(tempName);

            //Prime Number
            //=>
            //for (int i = 2; i <= 20; i++)
            //{
            //    int count = 0;
            //    //j = 2 
            //    for (int j = 2; j <= i / 2; j++)
            //    {
            //        if (i % j == 0)
            //        {
            //            count++;
            //        }
            //    }
            //    if (count == 0 && i != 1)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //Palindrome Number 
            //=>
            int n, r, sum = 0, temp;
            Console.Write("Enter the Number: ");
            n = int.Parse(Console.ReadLine());
            temp = n;
            while (n > 0)
            {
                r = n % 10;
                sum = (sum * 10) + r;
                n = n / 10;
            }
            if (temp == sum)
                Console.Write("Number is Palindrome.");
            else
                Console.Write("Number is not Palindrome");

            //Fibonacci series
            //=>
            //int fnum = 0;
            //int snum = 1;
            //int thirdnum = 0;

            //Console.WriteLine(fnum);
            //Console.WriteLine(snum);

            //for (int i = 0; i <= 100; i++)
            //{
            //    thirdnum = fnum + snum;
            //    Console.WriteLine(thirdnum);
            //    fnum = snum;
            //    snum = thirdnum;
            //    if (thirdnum >= 100)
            //    {
            //        break;
            //    }
            //}

            //Print character 
            //=>
            //string FirstName = "Akshay";
            //for (int i = 0; i < FirstName.Length; i++)
            //{
            //    if (i % 2 == 0 || i == 0)
            //    {
            //        Console.Write(FirstName[i]);
            //    }
            //}

            //Even Odd number
            //=>

            //Console.WriteLine("Please enter some number");
            //int num2 = Convert.ToInt32(Console.ReadLine());

            //if(num2 % 2 == 0)
            //{
            //    Console.WriteLine("Entered number is Even number");
            //}
            //else if(num2 == 0)
            //{
            //    Console.WriteLine("Entered number is Zero");
            //}
            //else
            //{
            //    Console.WriteLine("Entered number is Odd Number");
            //}

            //Factorial number
            //=>
            //Console.WriteLine("Please enter some number : ");
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //int FactNum = 1;
            //for (int i = num1; i >= 1; i--)
            //{
            //        FactNum = FactNum * i;
            //}
            //Console.WriteLine(FactNum);
        }
    }
}
