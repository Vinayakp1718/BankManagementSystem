using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
  public class BankAccount
  {
    public int AccountNumber;
    public string AccountHolder;
    public decimal Balance;

    public BankAccount(int accountNumber,string accountHolder,decimal balance)
    {
      AccountNumber = accountNumber;
      AccountHolder = accountHolder;
      Balance = balance;
    }
  }
}
