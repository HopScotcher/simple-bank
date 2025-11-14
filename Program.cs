using System;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;


namespace SimpleBank
{
    
    class Program
    {

        class BankAccount
        {
            private double _accountBalance;
            public string AccountName;
            public double deposit;
 
            
            public BankAccount(string accountName, double initBalance){
                AccountName = accountName;
                _accountBalance = initBalance;
            }


            public double Balance{
                 get{return _accountBalance;} 
                 private set{Deposit(deposit);}

            }

            public void Deposit(double deposit)
            {
                if(deposit <= 0)
                {
                    Console.WriteLine("Enter a valid amount to deposit");
                }
                else
                {
                 _accountBalance+=deposit;
                 string newRecord = $"DEPOSIT: Amount {deposit} deposited on {DateTime.Now.ToString()}. New Balance is {_accountBalance}\n";
                File.AppendAllText("Transactions.txt", newRecord);
                Console.WriteLine(newRecord);
                }
            }

            public void Withdraw(double withdrawalAmount)
            {
                if(withdrawalAmount > _accountBalance)
                {
                    Console.WriteLine("This account is not eligible for over-withdrawal");
                }
                else
                {
                _accountBalance-=withdrawalAmount;
                string newRecord = $"WITHDRAWAL: Amount {withdrawalAmount} withdrawn on {DateTime.Now.ToString()}. New Balance is {_accountBalance}\n";
                File.AppendAllText("Transactions.txt", newRecord);
                Console.WriteLine(newRecord);
                }
            }
        }

        


        static void Main()
        {

            Console.WriteLine("-----Welcome to Simple Bank---------");
            Console.WriteLine("Create an account from below:");

            Console.WriteLine("Account name:");
            string accountName = Console.ReadLine();

            Console.WriteLine("Deposit amount:");
            string initBalanceInput = Console.ReadLine();


            double initialBalance;
             
            if(double.TryParse(initBalanceInput, out initialBalance))
            {
                Console.WriteLine($"Deposit of {initialBalance} confirmed.");
                }
                else
                {
                    Console.WriteLine("enter a valid deposit amount");
                }

            BankAccount myBank = new BankAccount(accountName, initialBalance);
            
            while (true)
            {
                Console.WriteLine("\n");
                Console.WriteLine("SELECT FROM THE MENU:");
                Console.WriteLine("1. Deposit cash \n 2. Withdraw Cash \n 3. Check account balance \n 4. Exit simple bank");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.WriteLine("Enter amount to deposit");
                        string depoInput = Console.ReadLine();
                        double depoAmount;

                        double.TryParse(depoInput, out depoAmount);
                        myBank.Deposit(depoAmount);
                        break;
                    
                    case "2":
                        Console.WriteLine("Enter amount to withdraw");
                        string withdrawInput = Console.ReadLine();
                        double withdrawAmount;

                        double.TryParse(withdrawInput, out withdrawAmount);
                        myBank.Withdraw(withdrawAmount);
                        break;

                     case "3":
                        Console.WriteLine($"Account balance is {myBank.Balance}");
                        break;

                    case "4":
                        Console.WriteLine("Exiting Simple bank...");
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Please select a valid option");
                        continue;
                }
                
            }
    }}
}

