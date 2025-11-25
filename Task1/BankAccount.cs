public class BankAccount
{
    private string accountNumber;   // private field
    private double balance;         // private field

    // Public property with GET only
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property with GET but private SET
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance cannot be zero or negative!");
            }
        }
    }

    // Constructor
    public BankAccount(string accNum, double initialBalance)
    {
        accountNumber = accNum;
        Balance = initialBalance;   // uses private setter
    }

    // Deposit Method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Successfully deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
        }
    }

    // Withdraw Method
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Successfully withdrew: {amount}");
        }
        else
        {
            Console.WriteLine("Withdrawal failed! Invalid amount or insufficient balance.");
        }
    }
}
