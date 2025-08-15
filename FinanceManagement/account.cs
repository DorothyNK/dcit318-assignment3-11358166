namespace FinanceManagement
{
  public abstract class Account
  {
    public string AccountNumber { get; }
    public decimal Balance { get; protected set; }

    protected Account(string accountNumber, decimal balance)
    {
      AccountNumber = accountNumber;
      Balance = balance;
    }

    public abstract void ApplyTransaction(Transaction transaction);
  }
}
