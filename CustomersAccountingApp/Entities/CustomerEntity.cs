using System;

namespace CustomersAccountingApp.Entities
{
    public class CustomerEntity
    {
        public int Id { get; set; }
        public string Inn { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string RegAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
