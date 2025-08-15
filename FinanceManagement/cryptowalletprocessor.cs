namespace FinanceManagement
{
  public sealed class CryptoWalletProcessor : ITransactionProcessor
  {
    public void Process(Transaction transaction)
    {
      Console.WriteLine($"[CryptoWallet] Sent {transaction.Amount:C} for {transaction.Category}");
    }
  }
}
