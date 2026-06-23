namespace CustomersAccountingApp.Entities
{
    public class CurrencyEntity
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string CurrencyNumber { get; set; }

        public string Info { get { return $"{Code} | {Name}"; } }
    }
}
