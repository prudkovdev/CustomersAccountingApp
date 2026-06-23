namespace CustomersAccountingApp.Entities
{
    public static class UserAuthEntity
    {
        public static int Id { get; set; } = 0;
        public static string EmployeeFullName { get; set; } = string.Empty;
        public static string Login { get; set; } = string.Empty;
        private static string _role = string.Empty;
        public static string Role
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

        public static string Info { get { return $"{EmployeeFullName}: {Role}"; } }
        public static bool IsAuth
        {
            get { if (Id == 0) return false; else return true; }
        }
    }
}
