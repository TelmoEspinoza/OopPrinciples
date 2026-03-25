//Encapsulation is the principle of hiding the internal details of an object and only exposing a public interface.
//In this example, the BankAccount class has a public field for the balance, which can be accessed and modified directly from outside the class. This violates the principle of encapsulation, as it allows external code to manipulate the internal state of the BankAccount object without any control or validation.
namespace OopPrinciples.Encapsulation
{
    public class BankAccount
    {
        private decimal balance; // Private field, encapsulated
        public decimal GetBalance() // Public method to access the balance
        {
            return balance;
        }
        public BankAccount(decimal balance)
        {
            Deposit(balance);
        }
        // Public methods to modify the balance, providing controlled access
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                this.balance += amount;
            }
            else
            {
                throw new ArgumentException("Deposit amount must be positive.");
            }
        }
        // Public method to withdraw money, providing controlled access and validation
        public void Withdraw(decimal amount)
        {
            if (amount > 0)
            {
                if (amount <= balance)
                {
                    this.balance -= amount;
                }
                else
                    throw new InvalidOperationException("Insufficient funds.");
            }
            else
            {
                throw new ArgumentException("Withdrawal amount must be positive and less than or equal to the balance.");
            }
        }
    }
}