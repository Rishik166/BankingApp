// See https://aka.ms/new-console-template for more information
/*
 * *Class name: BankingApp#
 * Version 1
 * Author: James Connolly
 */


using System;
using System.ComponentModel.Design;
void BuildBankingApp()
{

    // intialise variable
    int choice;
    double depositAmount;
    double accountBalance = 1000.00;

    // Display the main menu screen
    Console.WriteLine(" please choose an option");
    Console.WriteLine("=========================");
    Console.WriteLine("1 - Deposit or withdraw funds");
    Console.WriteLine(" 2 - view current information");
    Console.WriteLine(" Please choose an option(1-2)");

    // Read users choice menu choice
    // Convert the string to an integer
    // using explicit typecasting

    choice = Convert.ToInt32(Console.ReadLine());

    /* The|| in the loop represents OR
     * Which means that a menu choice of 1 or 2
     * is accepted for this logical operation
    */
    if (choice == 1 || choice == 2)

    {

        // Valid menu choice
        if (choice == 1)
        {
            //Deposit or withdraw funds
            Console.WriteLine(" You have chosen to deposit or withdraw funds");
            Console.WriteLine(" How much do you want to deposit?");
            Console.WriteLine(" Enter amount including pence using a decimal point ");

            /* Typicall a currency value is input as a decimal value
           * so the "double" type is required to store the
           * deposit amount
            */
            depositAmount = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($" Your original account balance was {accountBalance}");

            /*This line of code is interpreted as
             *  account balance = accountbalance + deposit amount
             * This is an example of assignment operator
             */
            accountBalance += depositAmount;
            Console.WriteLine($"Your new account balance is {accountBalance}");


        }
        if (choice == 2)
        {
            //View current account information
            Console.WriteLine("You have chosen to view the current account information");
            Console.WriteLine($"Your current account balance is {accountBalance}");

        }
        
        }
        else
        {

        //view current account information
        accountBalance = 1000.00;
        Console.WriteLine($" Your current account balance is {accountBalance}");


    }


}

BuildBankingApp();