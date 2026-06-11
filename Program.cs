using BankManagementSystem.Models;
namespace BankManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
      Customer customer = new Customer();
      customer.Name = "John Doe";
      customer.Id = 1;
      Customer customer1 = new Customer();
      customer1.Name = "Jane Doe";
      customer1.Id = 2;
      Console.WriteLine($"Customer 1: {customer.Name}, Id: {customer.Id}");
      Console.WriteLine($"Customer 2: {customer1.Name}, Id: {customer1.Id}");
      Console.WriteLine("Hello, World!");

      Customer customer2 = new Customer(2,"Rahul","rahul@123","526286652");
      Console.WriteLine($"Customer 2: {customer2.Name}, Id: {customer2.Id}, Email: {customer2.Email}, Mobile: {customer2.MobileNumber}");

      BankAccount account1 = new BankAccount(1001, "Vinayak",10000);

      Console.WriteLine(account1.AccountNumber);
      Console.WriteLine(account1.AccountHolder);
      Console.WriteLine(account1.Balance);

    }
    }
}
