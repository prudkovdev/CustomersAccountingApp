using CustomersAccountingApp.Entities;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace CustomersAccountingApp.Database
{
    public static class DatabaseHelper
    {
        private static readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["customers_accounting"].ConnectionString;

        // branch entity
        public static List<BranchEntity> GetBranches()
        {
            var branches = new List<BranchEntity>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM branches", conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        branches.Add(new BranchEntity
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Bik = reader.GetString(2),
                            CorrAcc = reader.GetString(3)
                        });
            }

            return branches;
        }

        // current branch entity
        public static bool GetCurrentBranch(string bik)
        {
            string query = "SELECT * FROM branches WHERE bik = @bik";
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@bik", bik);
                    using (var reader = cmd.ExecuteReader())
                        if (reader.HasRows)
                        {
                            reader.Read();
                            CurrentBranchEntity.Id = reader.GetInt32(0);
                            CurrentBranchEntity.Name = reader.GetString(1);
                            CurrentBranchEntity.Bik = reader.GetString(2);
                            CurrentBranchEntity.CorrAcc = reader.GetString(3);
                            CurrentBranchEntity.BranchNumber = reader.GetString(4);

                            return true;
                        }
                }
            }

            return false;
        }

        // user auth entity
        public static bool Auth(string login, string password)
        {
            string query = "SELECT * FROM users " +
                "WHERE login = @login";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();
                            if (!Convert.ToBoolean(reader["is_blocked"]))
                            {
                                string storedPasswordHash = reader["password_hash"].ToString();
                                if (BCrypt.Net.BCrypt.Verify(password, storedPasswordHash))
                                {
                                    UserAuthEntity.Id = Convert.ToInt32(reader["id"]);
                                    UserAuthEntity.EmployeeFullName = reader["employee_full_name"].ToString();
                                    UserAuthEntity.Login = reader["login"].ToString();
                                    UserAuthEntity.Role = reader["role"].ToString();
                                    return true;
                                }
                            }
                            else
                                throw new Exception("Ваша учётная запись заблокирована. Обратитесь к администратору");
                        }
                        return false;
                    }
                }
            }
        }

        // user entity
        public static List<UserEntity> GetUsers()
        {
            var users = new List<UserEntity>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM users", conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                    {
                        users.Add(new UserEntity
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            EmployeeFullName = reader["employee_full_name"].ToString(),
                            Login = reader["login"].ToString(),
                            Role = reader["role"].ToString(),
                            IsBlocked = Convert.ToBoolean(reader["is_blocked"])
                        });
                    }
            }

            return users;
        }

        public static void InsertUser(UserEntity user)
        {
            string query = "INSERT INTO users (employee_full_name, login, password_hash, role, is_blocked) " +
                "VALUES (@employee_full_name, @login, @password_hash, @role, 0)";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@employee_full_name", user.EmployeeFullName);
                    cmd.Parameters.AddWithValue("@login", user.Login);
                    cmd.Parameters.AddWithValue("@password_hash", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateUser(UserEntity user)
        {
            string query = "UPDATE users SET " +
                "employee_full_name = @employee_full_name, " +
                "login = @login, " +
                "password_hash = @password_hash, " +
                "role = @role " +
                "WHERE id = @id";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", user.Id);
                    cmd.Parameters.AddWithValue("@employee_full_name", user.EmployeeFullName);
                    cmd.Parameters.AddWithValue("@login", user.Login);
                    cmd.Parameters.AddWithValue("@password_hash", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void BlockUser(int id)
        {
            string query = "UPDATE users SET is_blocked = 1 WHERE id = @id";
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UnblockUser(int id)
        {
            string query = "UPDATE users SET is_blocked = 0 WHERE id = @id";
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // customer entity
        public static void DeleteCustomer(int id)
        {
            string query = "UPDATE customers SET is_deleted = @is_deleted WHERE id = @id";
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@is_deleted", true);
                    cmd.ExecuteNonQuery();
                }
            }

            InsertRelationship(new RelationshipEntity
            {
                CustomerId = id,
                EmployeeId = UserAuthEntity.Id,
                BranchId = CurrentBranchEntity.Id,
                Datetime = DateTime.Now,
                Description = "Окончание взаимоотношений"
            });
        }

        // individual entity
        public static List<IndividualEntity> GetIndividuals()
        {
            var individuals = new List<IndividualEntity>();

            string query = "SELECT * FROM individuals JOIN customers ON id = customer_id";
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        individuals.Add(new IndividualEntity
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            FirstName = reader["first_name"].ToString(),
                            MiddleName = reader["middle_name"].ToString(),
                            LastName = reader["last_name"].ToString(),
                            Gender = Convert.ToBoolean(reader["gender"]),
                            BirthDate = Convert.ToDateTime(reader["birth_date"]),
                            Series = reader["series"].ToString(),
                            Number = reader["number"].ToString(),
                            DivisionCode = reader["division_code"].ToString(),
                            IssueDate = Convert.ToDateTime(reader["issue_date"]),
                            IssuedBy = reader["issued_by"].ToString(),
                            Inn = reader["inn"].ToString(),
                            Phone = reader["phone"].ToString(),
                            Email = reader["email"].ToString(),
                            RegAddress = reader["reg_address"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["created_at"]),
                            IsDeleted = Convert.ToBoolean(reader["is_deleted"])
                        });
            }

            return individuals;
        }

        public static IndividualEntity GetIndividual(string accountNumber)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT i.* FROM relationships AS r JOIN individuals AS i ON i.customer_id = r.customer_id JOIN accounts AS a ON a.product_id = r.id WHERE a.account_number = @account_number", conn))
                {
                    cmd.Parameters.AddWithValue("@account_number", accountNumber);
                    using (var reader = cmd.ExecuteReader())
                        if (reader.HasRows)
                        {
                            reader.Read();
                            return new IndividualEntity
                            {
                                Id = Convert.ToInt32(reader["customer_id"]),
                                FirstName = reader["first_name"].ToString(),
                                MiddleName = reader["middle_name"].ToString(),
                                LastName = reader["last_name"].ToString(),
                                Gender = Convert.ToBoolean(reader["gender"]),
                                BirthDate = Convert.ToDateTime(reader["birth_date"]),
                                Series = reader["series"].ToString(),
                                Number = reader["number"].ToString(),
                                DivisionCode = reader["division_code"].ToString(),
                                IssueDate = Convert.ToDateTime(reader["issue_date"]),
                                IssuedBy = reader["issued_by"].ToString()
                            };
                        }
                }
            }

            return null;
        }

        public static void InsertIndividual(IndividualEntity individual)
        {
            string query1 = "INSERT INTO customers (inn, phone, email, reg_address, created_at, is_deleted) " +
                "OUTPUT INSERTED.id " +
                "VALUES (@inn, @phone, @email, @reg_address, @created_at, @is_deleted)";

            string query2 = "INSERT INTO individuals (customer_id, first_name, middle_name, last_name, gender, birth_date, series, number, division_code, issue_date, issued_by) " +
                "VALUES (@customer_id, @first_name, @middle_name, @last_name, @gender, @birth_date, @series, @number, @division_code, @issue_date, @issued_by)";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd1 = new SqlCommand(query1, conn))
                {
                    cmd1.Parameters.AddWithValue("@inn", individual.Inn);
                    cmd1.Parameters.AddWithValue("@phone", individual.Phone);
                    cmd1.Parameters.AddWithValue("@email", individual.Email);
                    cmd1.Parameters.AddWithValue("@reg_address", individual.RegAddress);
                    cmd1.Parameters.AddWithValue("@created_at", DateTime.Now);
                    cmd1.Parameters.AddWithValue("@is_deleted", false);

                    int id = (int)cmd1.ExecuteScalar();
                    using (var cmd2 = new SqlCommand(query2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@customer_id", id);
                        cmd2.Parameters.AddWithValue("@first_name", individual.FirstName);
                        cmd2.Parameters.AddWithValue("@middle_name", individual.MiddleName);
                        cmd2.Parameters.AddWithValue("@last_name", individual.LastName);
                        cmd2.Parameters.AddWithValue("@gender", individual.Gender);
                        cmd2.Parameters.AddWithValue("@birth_date", individual.BirthDate);
                        cmd2.Parameters.AddWithValue("@series", individual.Series);
                        cmd2.Parameters.AddWithValue("@number", individual.Number);
                        cmd2.Parameters.AddWithValue("@division_code", individual.DivisionCode);
                        cmd2.Parameters.AddWithValue("@issue_date", individual.IssueDate);
                        cmd2.Parameters.AddWithValue("@issued_by", individual.IssuedBy);
                        cmd2.ExecuteNonQuery();

                        InsertRelationship(new RelationshipEntity
                        {
                            CustomerId = id,
                            EmployeeId = UserAuthEntity.Id,
                            BranchId = CurrentBranchEntity.Id,
                            Datetime = DateTime.Now,
                            Description = "Начало взаимоотношений"
                        });
                    }
                }
            }
        }

        public static void UpdateIndividual(IndividualEntity individual)
        {
            string query1 = "UPDATE individuals SET " +
                "first_name = @first_name, " +
                "middle_name = @middle_name, " +
                "last_name = @last_name, " +
                "gender = @gender, " +
                "birth_date = @birth_date, " +
                "series = @series, " +
                "number = @number, " +
                "division_code = @division_code, " +
                "issue_date = @issue_date, " +
                "issued_by = @issued_by " +
                "WHERE customer_id = @customer_id";

            string query2 = "UPDATE customers SET " +
                "inn = @inn, " +
                "phone = @phone, " +
                "email = @email, " +
                "reg_address = @reg_address " +
                "WHERE id = @id";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd1 = new SqlCommand(query1, conn))
                {
                    cmd1.Parameters.AddWithValue("@customer_id", individual.Id);
                    cmd1.Parameters.AddWithValue("@first_name", individual.FirstName);
                    cmd1.Parameters.AddWithValue("@middle_name", individual.MiddleName);
                    cmd1.Parameters.AddWithValue("@last_name", individual.LastName);
                    cmd1.Parameters.AddWithValue("@gender", individual.Gender);
                    cmd1.Parameters.AddWithValue("@birth_date", individual.BirthDate);
                    cmd1.Parameters.AddWithValue("@series", individual.Series);
                    cmd1.Parameters.AddWithValue("@number", individual.Number);
                    cmd1.Parameters.AddWithValue("@division_code", individual.DivisionCode);
                    cmd1.Parameters.AddWithValue("@issue_date", individual.IssueDate);
                    cmd1.Parameters.AddWithValue("@issued_by", individual.IssuedBy);
                    cmd1.ExecuteNonQuery();

                    using (var cmd2 = new SqlCommand(query2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@id", individual.Id);
                        cmd2.Parameters.AddWithValue("@inn", individual.Inn);
                        cmd2.Parameters.AddWithValue("@phone", individual.Phone);
                        cmd2.Parameters.AddWithValue("@email", individual.Email);
                        cmd2.Parameters.AddWithValue("@reg_address", individual.RegAddress);
                        cmd2.ExecuteNonQuery();

                        InsertRelationship(new RelationshipEntity
                        {
                            CustomerId = individual.Id,
                            EmployeeId = UserAuthEntity.Id,
                            BranchId = CurrentBranchEntity.Id,
                            Datetime = DateTime.Now,
                            Description = "Данные обновлены"
                        });
                    }
                }
            }
        }

        // company entity
        public static List<CompanyEntity> GetCompanies()
        {
            var companies = new List<CompanyEntity>();

            string query = "SELECT * FROM companies JOIN customers ON id = customer_id";
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        companies.Add(new CompanyEntity
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            FullName = reader["full_name"].ToString(),
                            ShortName = reader["short_name"].ToString(),
                            RegDate = Convert.ToDateTime(reader["reg_date"]),
                            RegNumber = reader["reg_number"].ToString(),
                            Kpp = reader["kpp"].ToString(),
                            Inn = reader["inn"].ToString(),
                            Phone = reader["phone"].ToString(),
                            Email = reader["email"].ToString(),
                            RegAddress = reader["reg_address"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["created_at"]),
                            IsDeleted = Convert.ToBoolean(reader["is_deleted"])
                        });
            }

            return companies;
        }

        public static void InsertCompany(CompanyEntity company)
        {
            string query1 = "INSERT INTO customers (inn, phone, email, reg_address, created_at, is_deleted) " +
                "OUTPUT INSERTED.id " +
                "VALUES (@inn, @phone, @email, @reg_address, @created_at, @is_deleted)";

            string query2 = "INSERT INTO companies (customer_id, full_name, short_name, reg_date, reg_number, kpp) " +
                "VALUES (@customer_id, @full_name, @short_name, @reg_date, @reg_number, @kpp)";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd1 = new SqlCommand(query1, conn))
                {
                    cmd1.Parameters.AddWithValue("@inn", company.Inn);
                    cmd1.Parameters.AddWithValue("@phone", company.Phone);
                    cmd1.Parameters.AddWithValue("@email", company.Email);
                    cmd1.Parameters.AddWithValue("@reg_address", company.RegAddress);
                    cmd1.Parameters.AddWithValue("@created_at", DateTime.Now);
                    cmd1.Parameters.AddWithValue("@is_deleted", false);

                    int id = (int)cmd1.ExecuteScalar();
                    using (var cmd2 = new SqlCommand(query2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@customer_id", id);
                        cmd2.Parameters.AddWithValue("@full_name", company.FullName);
                        cmd2.Parameters.AddWithValue("@short_name", company.ShortName);
                        cmd2.Parameters.AddWithValue("@reg_date", company.RegDate);
                        cmd2.Parameters.AddWithValue("@reg_number", company.RegNumber);
                        cmd2.Parameters.AddWithValue("@kpp", company.Kpp);
                        cmd2.ExecuteNonQuery();

                        InsertRelationship(new RelationshipEntity
                        {
                            CustomerId = id,
                            EmployeeId = UserAuthEntity.Id,
                            BranchId = CurrentBranchEntity.Id,
                            Datetime = DateTime.Now,
                            Description = "Начало взаимоотношений"
                        });
                    }
                }
            }
        }

        public static void UpdateCompany(CompanyEntity company)
        {
            string query1 = "UPDATE companies SET " +
                "full_name = @full_name, " +
                "short_name = @short_name, " +
                "reg_date = @reg_date, " +
                "reg_number = @reg_number, " +
                "kpp = @kpp " +
                "WHERE customer_id = @customer_id";

            string query2 = "UPDATE customers SET " +
                "inn = @inn, " +
                "phone = @phone, " +
                "email = @email, " +
                "reg_address = @reg_address " +
                "WHERE id = @id";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd1 = new SqlCommand(query1, conn))
                {
                    cmd1.Parameters.AddWithValue("@customer_id", company.Id);
                    cmd1.Parameters.AddWithValue("@full_name", company.FullName);
                    cmd1.Parameters.AddWithValue("@short_name", company.ShortName);
                    cmd1.Parameters.AddWithValue("@reg_date", company.RegDate);
                    cmd1.Parameters.AddWithValue("@reg_number", company.RegNumber);
                    cmd1.Parameters.AddWithValue("@kpp", company.Kpp);
                    cmd1.ExecuteNonQuery();

                    using (var cmd2 = new SqlCommand(query2, conn))
                    {
                        cmd2.Parameters.AddWithValue("@id", company.Id);
                        cmd2.Parameters.AddWithValue("@inn", company.Inn);
                        cmd2.Parameters.AddWithValue("@phone", company.Phone);
                        cmd2.Parameters.AddWithValue("@email", company.Email);
                        cmd2.Parameters.AddWithValue("@reg_address", company.RegAddress);
                        cmd2.ExecuteNonQuery();

                        InsertRelationship(new RelationshipEntity
                        {
                            CustomerId = company.Id,
                            EmployeeId = UserAuthEntity.Id,
                            BranchId = CurrentBranchEntity.Id,
                            Datetime = DateTime.Now,
                            Description = "Данные обновлены"
                        });
                    }
                }
            }
        }

        // relationship entity
        public static List<string[]> GetCustomerRelationships(int customerId)
        {
            var list = new List<string[]>();

            string query = "SELECT b.name, u.employee_full_name, r.datetime, r.description " +
                "FROM relationships AS r " +
                "JOIN users AS u ON u.id = r.employee_id " +
                "JOIN branches AS b ON b.id = r.branch_id " +
                "WHERE r.customer_id = @customer_id;";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customer_id", customerId);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(new string[]
                            {
                                reader.GetString(0),
                                reader.GetString(1),
                                reader.GetDateTime(2).ToString(),
                                reader.GetString(3)
                            });
                }
            }

            return list;
        }

        public static int InsertRelationship(RelationshipEntity relationship)
        {
            int id = 0;

            string query = "INSERT INTO relationships (customer_id, employee_id, branch_id, datetime, description) " +
                "OUTPUT INSERTED.id " +
                "VALUES (@customer_id, @employee_id, @branch_id, @datetime, @description)";
            
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customer_id", relationship.CustomerId);
                    cmd.Parameters.AddWithValue("@employee_id", relationship.EmployeeId);
                    cmd.Parameters.AddWithValue("@branch_id", relationship.BranchId);
                    cmd.Parameters.AddWithValue("@datetime", relationship.Datetime);
                    cmd.Parameters.AddWithValue("@description", relationship.Description);
                    id = (int)cmd.ExecuteScalar();
                }
            }

            return id;
        }

        // product type entity
        public static List<ProductTypeEntity> GetProductTypes(bool forIndividual, bool forCompany)
        {
            var list = new List<ProductTypeEntity>();

            var query = "SELECT * FROM product_types " +
                "WHERE for_individual = @for_individual " +
                "AND for_company = @for_company";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@for_individual", forIndividual);
                    cmd.Parameters.AddWithValue("@for_company", forCompany);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(new ProductTypeEntity
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                }
            }

            return list;
        }

        // currency entity
        public static List<CurrencyEntity> GetCurrencies()
        {
            var list = new List<CurrencyEntity>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM currencies", conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        list.Add(new CurrencyEntity
                        {
                            Id = reader.GetInt32(0),
                            Code = reader.GetString(1),
                            Name = reader.GetString(2),
                            CurrencyNumber = reader.GetString(3)
                        });
            }

            return list;
        }

        // product entity
        public static int InsertProduct(ProductEntity product)
        {
            int id = 0;

            string query = "INSERT INTO products (relationship_id, product_type_id, open_date, status) " +
                "OUTPUT INSERTED.relationship_id " +
                "VALUES (@relationship_id, @product_type_id, @open_date, @status)";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@relationship_id", product.Id);
                    cmd.Parameters.AddWithValue("@product_type_id", product.ProductTypeId);
                    cmd.Parameters.AddWithValue("@open_date", product.OpenDate);
                    cmd.Parameters.AddWithValue("@status", product.Status);
                    id = (int)cmd.ExecuteScalar();
                }
            }

            return id;
        }

        public static void UpdateProductStatus(int id, string status)
        {
            string query = "UPDATE products SET status = @status WHERE relationship_id = @id";
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // account entity
        public static List<string[]> GetIndividualAccounts(int customerId)
        {
            var list = new List<string[]>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT a.product_id, p_t.name, a.account_number, c.code, a.balance, p.status FROM accounts AS a JOIN currencies AS c ON c.id = a.currency_id JOIN products AS p ON p.relationship_id = a.product_id JOIN relationships AS r ON r.id = p.relationship_id JOIN product_types as p_t ON p_t.id = p.product_type_id WHERE r.customer_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", customerId);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(new string[]
                            {
                                reader.GetInt32(0).ToString(),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                reader.GetDecimal(4).ToString(),
                                reader.GetString(5)
                            });
                }
            }

            return list;
        }

        public static List<AccountEntity> GetAccounts(int customerID)
        {
            var list = new List<AccountEntity>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
	                    r.*,
	                    p.product_type_id,
	                    p.open_date,
	                    p.close_date,
	                    p.status,
	                    a.account_number,
	                    a.balance,
	                    a.currency_id,
	                    c.code,
	                    c.name,
	                    c.currency_number
                    FROM accounts AS a 
                    JOIN products AS p ON p.relationship_id = a.product_id 
                    JOIN relationships AS r ON r.id = p.relationship_id 
                    JOIN currencies AS c ON c.id = a.currency_id 
                    WHERE r.customer_id = @customer_id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@customer_id", customerID);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(new AccountEntity
                            {
                                Id = reader.GetInt32(0),
                                CustomerId = reader.GetInt32(1),
                                EmployeeId = reader.GetInt32(2),
                                BranchId = reader.GetInt32(3),
                                Datetime = reader.GetDateTime(4),
                                Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                                ProductTypeId = reader.GetInt32(6),
                                OpenDate = reader.GetDateTime(7),
                                CloseDate = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                                Status = reader.GetString(9),
                                AccountNumber = reader.GetString(10),
                                Balance = reader.GetDecimal(11),
                                CurrencyId = reader.GetInt32(12),
                                Currency = new CurrencyEntity
                                {
                                    Id = reader.GetInt32(12),
                                    Code = reader.GetString(13),
                                    Name = reader.GetString(14),
                                    CurrencyNumber = reader.GetString(15)
                                }
                            });
                }
            }

            return list;
        }

        public static AccountEntity GetAccount(int id)
        {
            string query = @"
                SELECT 
	                r.*,
	                p.product_type_id,
	                p.open_date,
	                p.close_date,
	                p.status,
	                a.account_number,
	                a.balance,
	                a.currency_id,
	                c.code,
	                c.name,
	                c.currency_number
                FROM accounts AS a 
                JOIN products AS p ON p.relationship_id = a.product_id 
                JOIN relationships AS r ON r.id = p.relationship_id 
                JOIN currencies AS c ON c.id = a.currency_id 
                WHERE a.product_id = @id";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                        if (reader.HasRows)
                        {
                            reader.Read();
                            return new AccountEntity
                            {
                                Id = reader.GetInt32(0),
                                CustomerId = reader.GetInt32(1),
                                EmployeeId = reader.GetInt32(2),
                                BranchId = reader.GetInt32(3),
                                Datetime = reader.GetDateTime(4),
                                Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                                ProductTypeId = reader.GetInt32(6),
                                OpenDate = reader.GetDateTime(7),
                                CloseDate = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                                Status = reader.GetString(9),
                                AccountNumber = reader.GetString(10),
                                Balance = reader.GetDecimal(11),
                                CurrencyId = reader.GetInt32(12),
                                Currency = new CurrencyEntity
                                {
                                    Id = reader.GetInt32(12),
                                    Code = reader.GetString(13),
                                    Name = reader.GetString(14),
                                    CurrencyNumber = reader.GetString(15)
                                }
                            };
                        }
                }
            }

            return null;
        }

        public static AccountEntity GetAccount(string accountNumber)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM accounts JOIN currencies ON id = currency_id WHERE account_number = @account_number", conn))
                {
                    cmd.Parameters.AddWithValue("@account_number", accountNumber);
                    using (var reader = cmd.ExecuteReader())
                        if (reader.HasRows)
                        {
                            reader.Read();
                            return new AccountEntity
                            {
                                Id = reader.GetInt32(0),
                                AccountNumber = reader.GetString(1),
                                CurrencyId = reader.GetInt32(2),
                                Balance = reader.GetDecimal(3),
                                Currency = new CurrencyEntity
                                {
                                    Id = reader.GetInt32(4),
                                    Code = reader.GetString(5),
                                    Name = reader.GetString(6),
                                    CurrencyNumber = reader.GetString(7)
                                }
                            };
                        }
                }
            }

            return null;
        }

        public static int InsertAccount(AccountEntity account)
        {
            int id = 0;

            string query = "INSERT INTO accounts (product_id, account_number, currency_id, balance) " +
                "OUTPUT INSERTED.product_id " +
                "VALUES (@product_id, @account_number, @currency_id, @balance)";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@product_id", account.Id);
                    cmd.Parameters.AddWithValue("@account_number", account.AccountNumber);
                    cmd.Parameters.AddWithValue("@currency_id", account.CurrencyId);
                    cmd.Parameters.AddWithValue("@balance", account.Balance);
                    id = (int)cmd.ExecuteScalar();
                }
            }

            return id;
        }

        public static Dictionary<string, string> GetPlaceholders1(int accountId)
        {
            var placeholders = new Dictionary<string, string>();

            string query = "SELECT " +
                "i.first_name, " +
                "i.middle_name, " +
                "i.last_name, " +
                "cust.inn, " +
                "cust.reg_address, " +
                "i.series, " +
                "i.number, " +
                "i.issue_date, " +
                "i.issued_by, " +
                "i.division_code," +
                "cust.email, " +
                "cust.phone, " +
                "a.account_number, " +
                "curr.name, " +
                "b.corr_acc, " +
                "b.name, " +
                "b.bik " +
                "FROM accounts AS a " +
                "JOIN currencies AS curr ON curr.id = a.currency_id " +
                "JOIN products AS p ON p.relationship_id = a.product_id " +
                "JOIN relationships AS r ON r.id = a.product_id " +
                "JOIN branches AS b ON b.id = r.branch_id " +
                "JOIN individuals AS i ON i.customer_id = r.customer_id " +
                "JOIN customers AS cust ON cust.id = r.customer_id " +
                "WHERE a.product_id = @id";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", accountId);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            placeholders = new Dictionary<string, string>
                            {
                                ["cd"] = DateTime.Now.ToLongDateString(),
                                ["ifn"] = $"{reader.GetString(2)} {reader.GetString(0)} {reader.GetString(1)}",
                                ["inn"] = reader.GetString(3),
                                ["ra"] = reader.GetString(4),
                                ["series"] = reader.GetString(5),
                                ["number"] = reader.GetString(6).ToString(),
                                ["id"] = reader.GetDateTime(7).ToLongDateString(),
                                ["ib"] = reader.GetString(8),
                                ["dc"] = reader.GetString(9),
                                ["email"] = reader.GetString(10),
                                ["phone"] = reader.GetString(11),
                                ["an"] = reader.GetString(12),
                                ["currency"] = reader.GetString(13),
                                ["ca"] = reader.GetString(14),
                                ["bn"] = reader.GetString(15),
                                ["bik"] = reader.GetString(16)
                            };
                }
            }

            return placeholders;
        }

        private static void CanDepositCash(int account_id, decimal amount)
        {
            var account = GetAccount(account_id);
            if (amount < 10 && account.Currency.Code == "RUB")
                throw new Exception("Нельзя внести меньше десяти рублей");
            else if (amount > 6000000 && account.Currency.Code == "RUB")
                throw new Exception("Нельзя внести больше шести миллионов рублей за раз");
            else if (account.Status == "CLOSED" || account.Status == "BLOCKED")
                throw new Exception("Счёт закрыт или заблокирован");
        }

        public static bool DepositCash(int accountId, decimal amount, int employeeId)
        {
            CanDepositCash(accountId, amount);

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string query1 = "UPDATE accounts SET balance = balance + @amount WHERE product_id = @account_id";
                        using (var cmd = new SqlCommand(query1, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@account_id", accountId);
                            cmd.ExecuteNonQuery();
                        }

                        string query2 = "INSERT INTO cash_transactions (account_id, amount, type, employee_id) " +
                            "VALUES (@account_id, @amount, @type, @employee_id)";
                        
                        using (var cmd = new SqlCommand(query2, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@account_id", accountId);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@type", "DEPOSIT");
                            cmd.Parameters.AddWithValue("@employee_id", employeeId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        private static void CanWithdraw(int account_id, decimal amount)
        {
            var account = GetAccount(account_id);
            if (account.Balance < amount)
                throw new Exception("Недостаточно средств на счете");
            else if (amount < 10 && account.Currency.Code == "RUB")
                throw new Exception("Нельзя выдать меньше десяти рублей");
            else if (amount > 6000000 && account.Currency.Code == "RUB")
                throw new Exception("Нельзя выдать больше шести миллионов рублей за раз");
            else if (account.Status == "CLOSED" || account.Status == "BLOCKED")
                throw new Exception("Счёт закрыт или заблокирован");
        }

        public static bool WithdrawCash(int accountId, decimal amount, int employeeId)
        {
            CanWithdraw(accountId, amount);

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string query1 = "UPDATE accounts SET balance = balance - @amount WHERE product_id = @account_id";
                        using (var cmd = new SqlCommand(query1, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@account_id", accountId);
                            cmd.ExecuteNonQuery();
                        }

                        string query2 = "INSERT INTO cash_transactions (account_id, amount, type, employee_id) " +
                            "VALUES (@account_id, @amount, @type, @employee_id)";

                        using (var cmd = new SqlCommand(query2, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@account_id", accountId);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@type", "WITHDRAWAL");
                            cmd.Parameters.AddWithValue("@employee_id", employeeId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        private static void CanInternalTransfer(int accountID, decimal amount)
        {
            var account = GetAccount(accountID);
            if (account.Balance < amount)
                throw new Exception("Недостаточно средств на счете");
            else if (amount < 10 && account.Currency.Code == "RUB")
                throw new Exception($"Нельзя перевести меньше 10 рублей");
            else if (amount > 6000000 && account.Currency.Code == "RUB")
                throw new Exception($"Нельзя перевести больше шести миллионов рублей за раз");
            else if (account.Status == "CLOSED" || account.Status == "BLOCKED")
                throw new Exception("Счёт закрыт или заблокирован");
        }

        public static void InternalTransfer(int fromAccountID, int toAccountID, decimal amount, int employeeID, string description)
        {
            CanInternalTransfer(fromAccountID, amount);

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string query1 = "UPDATE accounts SET balance = balance - @amount WHERE product_id = @from_account_id";
                        using (var cmd = new SqlCommand(query1, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@from_account_id", fromAccountID);
                            cmd.ExecuteNonQuery();
                        }

                        string query2 = "UPDATE accounts SET balance = balance + @amount WHERE product_id = @to_account_id";
                        using (var cmd = new SqlCommand(query2, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@to_account_id", toAccountID);
                            cmd.ExecuteNonQuery();
                        }

                        string query3 = "INSERT INTO internal_transfers (from_account_id, to_account_id, amount, employee_id, description) " +
                            "VALUES (@from_account_id, @to_account_id, @amount, @employee_id, @description)";

                        using (var cmd = new SqlCommand(query3, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@from_account_id", fromAccountID);
                            cmd.Parameters.AddWithValue("@to_account_id", toAccountID);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@employee_id", employeeID);
                            cmd.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception(ex.Message);
                    }
                }
            }
        }
    }
}
