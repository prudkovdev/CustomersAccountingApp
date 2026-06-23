using CustomersAccountingApp.Database;
using CustomersAccountingApp.Entities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class InternalTransferForm : Form
    {
        private AccountEntity _fromAccount;
        private List<AccountEntity> _toAccounts;
        private AccountEntity _toAccount;

        public InternalTransferForm(int fromAccountID, int customerID)
        {
            InitializeComponent();
            _fromAccount = DatabaseHelper.GetAccount(fromAccountID);
            _toAccounts = DatabaseHelper.GetAccounts(customerID);
            _toAccount = null;

            var accounts = new List<AccountEntity>();
            foreach (var account in _toAccounts)
            {
                if (account.Id == fromAccountID)
                {
                    accounts.Add(account);
                }
                else if (account.Status == "BLOCKED" || account.Status == "CLOSED")
                {
                    accounts.Add(account);
                }
            }

            foreach (var account in accounts)
                _toAccounts.Remove(account);
        }

        private void InternalTransferForm_Load(object sender, System.EventArgs e)
        {
            fromAccountTB.Text = _fromAccount.Info;
            toAccountCB.DataSource = _toAccounts;
            toAccountCB.DisplayMember = "Info";
            toAccountCB.SelectedIndex = 0;
        }

        private void toAccountCB_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            _toAccount = toAccountCB.Items[toAccountCB.SelectedIndex] as AccountEntity;
        }

        private void radioButton1_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radioButton1.Checked)
            {
                toAccountCB.Enabled = true;
                toAccountMTB.Enabled = false;
                searchButton.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radioButton2.Checked)
            {
                toAccountMTB.Enabled = true;
                searchButton.Enabled = true;
                toAccountCB.Enabled = false;
            }
        }

        private void searchButton_Click(object sender, System.EventArgs e)
        {
            if (string.IsNullOrEmpty(toAccountMTB.Text) || toAccountMTB.Text.Length != 20)
                return;

            var account = DatabaseHelper.GetAccount(toAccountMTB.Text);
            if (account == null)
            {
                MessageBox.Show("Счёт не найден", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            _toAccount = account;

            var individual = DatabaseHelper.GetIndividual(toAccountMTB.Text);
            ownerAccountLbl.Text = (individual.FullName.Length < 26) ? individual.FullName : individual.FullName.Remove(26) + "...";
            currencyAccountLbl.Text = account.Currency.Info;
        }

        private void confirmButton_Click(object sender, System.EventArgs e)
        {
            if (_toAccount == null) return;
            else if (string.IsNullOrEmpty(amountTB.Text))
            {
                MessageBox.Show("Введите сумму перевода", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                decimal amount = Convert.ToDecimal(amountTB.Text);
                DatabaseHelper.InternalTransfer(_fromAccount.Id, _toAccount.Id, amount, UserAuthEntity.Id, descriptionTB.Text);
                MessageBox.Show("Перевод успешно совершён", string.Empty,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void cancelButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
