using System;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project_ATMBankingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create a new account
            //  Generates a random account number
            //  Collects user name and 4 - digit PIN
            //Log in using your account number
            //Check balance
            //Deposit money
            //Withdraw money
            //View transaction history
            //Exit
            //Change menu options based on user status:
            //  Logged in
            //  Not logged in
            //Displays all previous transactions for the logged-in account.
            //Includes date, transaction type, amount, and resulting balance

            //generate infinite loop tp keep Program Running.
            //
            Console.WriteLine("Welcome to ATM Banking system");
            Dictionary<int, string> accountData = new Dictionary<int, string>();
            Dictionary<string, double> transactionHistory = new Dictionary<string, double>();
            Dictionary<int, string> optionMenu = new Dictionary<int, string>()
            {
                {1, "Create a new account" },
                {2, "Log in using your account number" },
                {3, "Check balance" },
                {4, "Deposit money" },
                {5, "Withdraw money"},
                {6, "View transaction history" },
                {7, "Exit" }
            };

            string status = "Not logged in";
            double balance = 0;


            while (true)
            {
                Console.WriteLine($"\nStatus : {status}");
                if (status == "Logged in")
                {
                    for (int i = 3; i <= 7; i++)
                    {
                        Console.WriteLine($"{i}) {optionMenu[i]}");
                    }

                }
                else
                {
                    for (int i = 1; i <= 2; i++)
                    {
                        Console.WriteLine($"{i}) {optionMenu[i]}");
                    }
                }
                    Console.Write("Please select Option No : ");
                bool validOption = int.TryParse(Console.ReadLine(), out int optionNo);
                if (validOption)
                {
                    if (optionNo >= 1 && optionNo <= 7)
                    {
                        if (optionNo == 7)
                        {
                            Console.WriteLine("Exiting....");
                            break;
                        }
                        switch (optionNo)
                        {
                            case 1:
                                //Genarates Random Account Number
                                int accountNo =  new Random().Next(1000000 , 9999999);
                                Console.Write("Please Enter your Name : ");
                                string? inputName = Console.ReadLine();

                                Console.Write("Please Add 4 digit account PIN : ");
                                bool validPIN = int.TryParse(Console.ReadLine(), out int inputPin);
                                if ((validPIN && inputPin.ToString().Length == 4)
                                    && !string.IsNullOrEmpty(inputName))
                                {
                                    accountData.Add(accountNo, inputName + " - " + inputPin);
                                    Console.WriteLine($"Account Created Successfully.\nYour Account Number is: {accountNo}\t Name: {inputName}\t PIN: {inputPin}");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Input");
                                }
                                break;
                            case 2:
                                //Login UserAccount
                                Console.Write("Please Enter your Account Nimber to Login : ");
                                bool isAuthunticated = int.TryParse(Console.ReadLine(), out int userBankAccountNo);
                                if(isAuthunticated)
                                {
                                    bool LoogingCheck = accountData.TryGetValue(userBankAccountNo, out string? userData);
                                    if (LoogingCheck)
                                    {
                                        Console.WriteLine($"Login Successfull.\nWelcome {userData.Split(" - ")[0]}");
                                        status = "Logged in";
                                    }
                                    else
                                    {
                                        Console.WriteLine("Account Not Found");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input");
                                }
                                break;
                            case 3:
                                if(status == "Logged in")
                                {
                                    Console.WriteLine($"Your Current balance is : {balance} ");
                                }
                                else
                                {
                                    Console.WriteLine("Please Login Your Account");
                                }
                                    break;
                            case 4:
                                if (status == "Logged in")
                                {
                                    Console.Write("Please Enter the amount to Deposit : ");
                                    bool validDepAmount = double.TryParse(Console.ReadLine(), out double depAmount);
                                    if (validDepAmount && depAmount > 0)
                                    {
                                        balance += depAmount;
                                        Console.WriteLine($"Successful Operation \t Deposit Amount : {depAmount}  \t your current balance : {balance}");
                                        transactionHistory.Add("Date : " + DateTime.Now.ToString() +"\tTransaction Type : Deposit" +"\tAmount : "+ depAmount +"\tBalance : ", balance);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid Deposit");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Please Login Your Account");
                                }
                                
                                break;
                            case 5:
                                if (status == "Logged in")
                                {
                                    Console.Write("Please Enter the amount to Withdraw : ");
                                    bool validWithAmount = double.TryParse(Console.ReadLine(), out double withAmount);
                                    if (validWithAmount && withAmount > 0 && withAmount <= balance)
                                    {
                                        balance -= withAmount;
                                        Console.WriteLine($"Successful Operation \t Withdraw Amount : {withAmount}  \t your current balance : {balance}");
                                        transactionHistory.Add("Date : " + DateTime.Now.ToString() + "\tTransaction Type : Withdraw" + "\tAmount : " + withAmount + "\tBalance : ", balance);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid Withdraw");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Please Login Your Account");
                                }

                                break;
                            case 6:
                                if (status == "Logged in")
                                {
                                    foreach (var item in transactionHistory)
                                    {
                                        Console.WriteLine(item.Key + item.Value);
                                    }
                                } 
                                else
                                {
                                    Console.WriteLine("Please Login Your Account");
                                }
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input");
                    }


                }


            }

        }
    }
}
