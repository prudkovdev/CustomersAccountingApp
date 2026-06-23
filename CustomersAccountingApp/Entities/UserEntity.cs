namespace CustomersAccountingApp.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }
        public string EmployeeFullName { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        private string _role;
        public string Role
        {
            get { return _role; }
            set
            {
                if (value == "Администратор" || value == "Операционист")
                    _role = value;
                else
                    throw new System.Exception("Роль не соотвествует ни одной из определённых в системе ролей");
            }
        }

        public bool IsBlocked { get; set; }
    }
}
