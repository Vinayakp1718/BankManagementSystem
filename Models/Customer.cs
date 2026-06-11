using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
  internal class Customer
  {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string MobileNumber { get; set; }
    public Customer()
    {
    }
    public Customer(int Id,string Name,string Email,String MobileNumber)
    {
      this.Id = Id;
      this.Name = Name;
      this.Email = Email;
      this.MobileNumber = MobileNumber;
    }

  }
}
