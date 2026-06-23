using System;

namespace CustomersAccountingApp.Entities
{
    public class CompanyEntity : CustomerEntity
    {
        public string FullName { get; set; }
        public string ShortName { get; set; }
        public DateTime RegDate { get; set; }
        public string RegNumber { get; set; }
        public string Kpp { get; set; }
    }
}
