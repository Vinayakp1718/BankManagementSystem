using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Interfaces
{
  public interface ITransaction
  {
    void Deposit(decimal amount);

    void Withdraw(decimal amount);
  }
}
