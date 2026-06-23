using System;

namespace CustomersAccountingApp.Entities
{
    public class IndividualEntity : CustomerEntity
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public bool Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Series { get; set; }
        public string Number { get; set; }
        public string DivisionCode { get; set; }
        public DateTime IssueDate { get; set; }
        public string IssuedBy { get; set; }
    
        public string FullName { get { return $"{LastName} {FirstName} {MiddleName}"; } } 
    }
}
