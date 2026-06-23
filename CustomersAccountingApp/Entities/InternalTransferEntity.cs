using System;

namespace CustomersAccountingApp.Entities
{
    public class InternalTransferEntity
    {
        public int ID { get; set; }
        public int FromAccountID { get; set; }
        public int ToAccountID { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public int EmployeeID { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
    }
}
