using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace QueenslandCompetitionApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //define variables
            string motto = "The stars shine in Queensland.";
            double adultPrice = 20d;
            int[] num = new int[3];
            string[] numType = { "adult", "child", "senior" };
            double[] price = { adultPrice, adultPrice / 2d, adultPrice * 0.7d };

            //show the motto
            ShowMotto(motto);

            //input the number of tickets
            PromptNumber(num, numType);

            //display a statement that shows a statistic of visitors attending
            ShowStatement(adultPrice, num, numType, price);

            //display the message based on the number of tickets
            ShowMessage(num);

        }

        //method to show the motto
        static void ShowMotto(string str)
        {
            string topLine = new string('*', str.Length + 4);
            string secLine = '*' + new string(' ', str.Length + 2) + '*';
            string thdLine = $"* {str} *";
            Console.WriteLine("{0}\n{1}\n{2}\n{1}\n{0}\n", topLine, secLine, thdLine);
        }

        //method to prompt the user for the number of tickets
        static int[] PromptNumber(int[] num, string[] numType)
        {
            for (int i = 0; i < num.Length; i++)
            {
                Console.Write($"Please enter number of {numType[i]}:");
                while (!int.TryParse(Console.ReadLine(), out num[i]))
                {
                    Console.Write($"Please enter an integer for the number of {numType[i]}: ");
                }
                Console.WriteLine($"Number of {numType[i]} is {num[i]}");
            }

            return num;
        }

        //method to show the message based on the number of tickets
        static void ShowMessage(int[] num)
        {
            bool adultSmallerRest = num[0] <= num[1] + num[2];
            bool childGreaterSenior = num[1] >= num[2];
            if (adultSmallerRest)
            {
                Console.WriteLine("The competition is becoming a festival for everyone!");
            }
            else if (childGreaterSenior)
            {
                Console.WriteLine("The competition is attracting more and more young people!");
            }
            else
            {
                Console.WriteLine("The competition should have more space for kids!");
            }

        }

        //method to show the statement that shows a statistic of visitors attending
        static void ShowStatement(double adultPrice, int[] num, string[] numType, double[] price)
        {
            double revenue = (double)(num[0] * price[0] + num[1] * price[1] + num[2] * price[2]);

            Console.WriteLine("{0, -8}{1, -8}{2, -8}{3, -8}", " ", "Price", "Number", "Amount");

            for (int i = 0; i < num.Length; i++)
            {
                Console.WriteLine("{0, -8}{1, -8}{2, -8}{3, -8}", numType[i], price[i].ToString("C2"), num[i], (price[i] * num[i]).ToString("C2"));
            }

            Console.WriteLine("Total revenue is " + revenue.ToString("C2"));
        }
    }
}
