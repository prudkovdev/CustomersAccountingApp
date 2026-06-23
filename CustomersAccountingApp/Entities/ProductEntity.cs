using System;

namespace CustomersAccountingApp.Entities
{
    public class ProductEntity : RelationshipEntity
    {
        public int ProductTypeId { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
        public string Status { get; set; }
    }
}
