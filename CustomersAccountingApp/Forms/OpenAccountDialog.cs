using CustomersAccountingApp.Database;
using CustomersAccountingApp.Entities;
using CustomersAccountingApp.Utilities;
using System;
using System.IO;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class OpenAccountDialog : Form
    {
        private IndividualEntity _individual;
        private CompanyEntity _company;

        public OpenAccountDialog(IndividualEntity individual)
        {
            InitializeComponent();
            _individual = individual;
        }

        public OpenAccountDialog(CompanyEntity company)
        {
            InitializeComponent();
            _company = company;
        }

        private void OpenAccountDialog_Load(object sender, EventArgs e)
        {
            var currencies = DatabaseHelper.GetCurrencies();
            currencyCB.DataSource = currencies;
            currencyCB.DisplayMember = "Info";
            currencyCB.SelectedIndex = 0;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void openButton_Click(object sender, EventArgs e)
        {
            var currency = currencyCB.Items[currencyCB.SelectedIndex] as CurrencyEntity;

            int customerId = ((_individual != null) ? _individual.Id : _company.Id);
            var account = new AccountEntity()
            {
                CustomerId = customerId,
                EmployeeId = UserAuthEntity.Id,
                BranchId = CurrentBranchEntity.Id,
                Datetime = DateTime.Now,
                Description = "Создание текущего (расчётного) счёта",
                ProductTypeId = 1,
                OpenDate = DateTime.Now,
                Status = "ACTIVE",
                AccountNumber = AccountNumberGenerator.GenerateAccountNumber(currency.CurrencyNumber, CurrentBranchEntity.BranchNumber),
                CurrencyId = currency.Id,
                Balance = 0
            };

            account.Id = DatabaseHelper.InsertRelationship(account);
            DatabaseHelper.InsertProduct(account);
            DatabaseHelper.InsertAccount(account);

            MessageBox.Show("Текущий (расчётный) счёт успешно открыт", "Уведомление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            string documentsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
            if (!Directory.Exists(documentsPath))
                Directory.CreateDirectory(documentsPath);

            bool isSuccess;
            if (_individual != null) isSuccess = DocumentFormation.CreateIndividualAccountContract(account, documentsPath);
            else isSuccess = DocumentFormation.CreateIndividualAccountContract(account, documentsPath);

            if (isSuccess)
            {
                MessageBox.Show("Договор банковского счёта успешно сформирован", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(documentsPath);
            }

            Close();
        }
    }
}
