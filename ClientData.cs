using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp
{

   internal class Password
    {
        private readonly string _pin;
        private int _failedAttempts; 
        private int MaxAttempts = 3;

        public bool IsLocked => _failedAttempts >= MaxAttempts; 
        public Password(string pin)
        {
            if (pin.Length != 4 || !pin.All(char.IsDigit))
                throw new ArgumentException("PIN must be exactly 4 digits.");

            _pin = pin;
        }

        public bool Verify(string inputPin)
        {
            if (IsLocked)
                return false;

            if (_pin == inputPin)
            { 
            _failedAttempts = 0;
                return true;
            
            }

            _failedAttempts ++;
            return false; 
        }

        public int AttemptsLeft => MaxAttempts - _failedAttempts;

    }
    internal class ClientData
    {
        private int accountBalance;
       

        
        public int AccountBalance
        {
            get { return accountBalance; }
            set { accountBalance = value; }
        }

        public ClientData( int balance)
        {
            accountBalance = balance;
        }



        public bool Deposit(int amount)
        {
            if (amount <= 0)
                return false;

            accountBalance += amount;
            return true;
        }


        public bool Withdraw(int amoun)
        {

            if (amoun <= accountBalance)
            {

                accountBalance -= amoun;

                return true;

            }
            else
            {
                return false;
            }
        }
            
   
        public int GetBalance()
        {
            Console.WriteLine($"Your balance is: {accountBalance}$");
            return accountBalance;
            
        }

       
       
    }
}
