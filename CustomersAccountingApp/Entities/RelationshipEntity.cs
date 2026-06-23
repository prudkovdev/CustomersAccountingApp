using System;

namespace CustomersAccountingApp.Entities
{
    public class RelationshipEntity
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }
        public int BranchId { get; set; }
        public DateTime Datetime { get; set; }
        public string Description { get; set; }
    }
}
