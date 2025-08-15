namespace FinanceManagement
{
  public sealed class SavingsAccount : Account
  {
    public SavingsAccount(string accountNumber, decimal balance)
        : base(accountNumber, balance) { }

    public override void ApplyTransaction(Transaction transaction)
    {
      Balance -= transaction.Amount;
    }
  }
}
