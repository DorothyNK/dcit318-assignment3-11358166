namespace FinanceManagement
{
  public class FinanceApp
  {
    private readonly List<Transaction> _transactions = new();

    public void Run()
    {
      var acct = new SavingsAccount("SA-001", 1000m);

      var t1 = new Transaction(1, DateTime.Now, 120m, "Groceries");
      var t2 = new Transaction(2, DateTime.Now, 300m, "Utilities");
      var t3 = new Transaction(3, DateTime.Now, 700m, "Entertainment");

      ITransactionProcessor p1 = new MobileMoneyProcessor();
      ITransactionProcessor p2 = new BankTransferProcessor();
      ITransactionProcessor p3 = new CryptoWalletProcessor();

      p1.Process(t1);
      acct.ApplyTransaction(t1);

      p2.Process(t2);
      acct.ApplyTransaction(t2);

      p3.Process(t3);
      acct.ApplyTransaction(t3);

      _transactions.AddRange(new[] { t1, t2, t3 });

      Console.WriteLine($"[FinanceApp] Final balance in {acct.AccountNumber}: {acct.Balance:C}");
    }
  }
}
