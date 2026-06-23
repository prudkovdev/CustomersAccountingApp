namespace CustomersAccountingApp.Entities
{
    public class AccountEntity : ProductEntity
    {
        public string AccountNumber { get; set; }
        public int CurrencyId { get; set; }
        public decimal Balance { get; set; }

        public CurrencyEntity Currency { get; set; }

        public string Info { get { return $"№{AccountNumber} | {Balance} {Currency.Code}"; } }
    }
}
