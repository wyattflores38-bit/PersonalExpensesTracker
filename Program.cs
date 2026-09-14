using System;
namespace PersonalExpensesTracker
{
    internal class Program
    {
        static void Main(string[] args)

        {
            Console.WriteLine("Personal Expenses Tracker\n");

            Console.WriteLine("Enter 1 - for Weekly Expenses");
            Console.WriteLine("Enter 2 - for Monthly Expenses");
            Console.WriteLine("Enter 3 - for Yearly Expenses");
            Console.WriteLine("x - to Exit \n");

            Console.Write("Input the number to see your Expenses: ");

            string weeklyCode, monthlyCode, yearlyCode;
            string checkExpenses = Console.ReadLine();

            while (checkExpenses != "x")
            {
                if (checkExpenses == "1")
                {
                    Console.WriteLine("Choose Expenses You Want To See \n");
                    Console.WriteLine("Type 1 - Utilities and Bills");
                    Console.WriteLine("Type 2 - Groceries and Foods");
                    Console.WriteLine("Type 3 - Entertaiment");
                    Console.WriteLine("Type 0 - Back to main menu \n");

                    Console.Write("Input Option: ");
                    int weeklyInput = Convert.ToInt16(Console.ReadLine());

                    switch (weeklyInput)
                    {
                        case 1:
                            Console.WriteLine("1ST week Utilities and Bills Expenses: PHP 670.33");
                            Console.WriteLine("2ND week Utilities and Bills Expenses: PHP 705.42 \n");
                            break;
                        case 2:
                            Console.WriteLine("1ST week Groceries and Foods Expenses: PHP 565 ");
                            Console.WriteLine("2ND week Groceries and Foods Expenses: PHP 786 \n");
                            break;
                        case 3:
                            Console.WriteLine("1ST week Entertaiment Expenses: PHP 300");
                            Console.WriteLine("2ND week Entertaiment Expenses: PHP 300 \n");
                            break;
                        case 0:
                            Console.WriteLine("Going back to menu... \n");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Going back to menu... \n");
                            break;
                    }
                }

                else if (checkExpenses == "2")
                {
                    Console.WriteLine("Choose Expenses You Want To See \n");
                    Console.WriteLine("Type 1 - Utilities and Bills");
                    Console.WriteLine("Type 2 - Groceries and Foods");
                    Console.WriteLine("Type 3 - Entertaiment");
                    Console.WriteLine("Type 0 - Back to main menu \n");

                    Console.Write("Input Option: ");
                    int monthlyInput = Convert.ToInt16(Console.ReadLine());

                    switch (monthlyInput)
                    {
                        case 1:
                            Console.WriteLine("1ST month Utilities and Bills Expenses: PHP 2681.33");
                            Console.WriteLine("2ND month Utilities and Bills Expenses: PHP 2821.68 \n");
                            break;
                        case 2:
                            Console.WriteLine("1ST month Groceries and Foods Expenses: PHP 2260");
                            Console.WriteLine("2ND month Groceries and Foods Expenses: PHP 3144 \n");
                            break;
                        case 3:
                            Console.WriteLine("1ST month Entertaiment Expenses: PHP 1200");
                            Console.WriteLine("2ND month Entertaiment Expenses: PHP 1200 \n");
                            break;
                        case 0:
                            Console.WriteLine("Going back to main menu... \n");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Going back to menu... \n");
                            break;
                    }
                }

                else if (checkExpenses == "3")
                {
                    Console.WriteLine("Choose Expenses You Want To See \n");
                    Console.WriteLine("Type 1 - Utilities and Bills");
                    Console.WriteLine("Type 2 - Groceries and Foods");
                    Console.WriteLine("Type 3 - Entertaiment");
                    Console.WriteLine("Type 0 - Back to main menu \n");

                    Console.Write("Enter Option: ");
                    int yearlyInput = Convert.ToInt16(Console.ReadLine());

                    switch (yearlyInput)
                    {
                        case 1:
                            Console.WriteLine("1ST month Utilities and Bills Expenses: PHP 32175.96");
                            Console.WriteLine("2ND month Utilities and Bills Expenses: PHP 33860.16 \n");
                            break;
                        case 2:
                            Console.WriteLine("1ST month Groceries and Foods Expenses: PHP 27120");
                            Console.WriteLine("2ND month Groceries and Foods Expenses: PHP 37728 \n");
                            break;
                        case 3:
                            Console.WriteLine("1ST month Entertaiment Expenses: PHP 14400");
                            Console.WriteLine("2ND month Entertaiment Expenses: PHP 14400 \n");
                            break;
                        case 0:
                            Console.WriteLine("Going back to main menu... \n");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Going back to main menu... \n");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Option. Please try again. \n");
                }

                Console.WriteLine("Enter 1 - for Weekly Expenses");
                Console.WriteLine("Enter 2 - for Monthly Expenses");
                Console.WriteLine("Enter 3 - for Yearly Expenses");
                Console.WriteLine("x - to Exit \n");

                Console.Write("Input Option: ");
                checkExpenses = Console.ReadLine();
            }

            Console.WriteLine("Goodbye!");
        }
    }
}