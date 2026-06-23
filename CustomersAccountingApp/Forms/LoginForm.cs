using CustomersAccountingApp.Database;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void CaptchaValidate()
        {
            var captchaForm = new CaptchaForm();
            captchaForm.ShowDialog();
            if (captchaForm.isCompleted == false)
                CaptchaValidate();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                string path = "bik.txt";
                if (File.Exists(path))
                    using (var sr = new StreamReader(path))
                    {
                        string line;
                        if ((line = sr.ReadLine()) != null)
                            line = line.Trim();

                        if (line.Length == 9)
                            if (DatabaseHelper.GetCurrentBranch(line))
                                return;
                    }
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MessageBox.Show("Инициализация отделения не была совершена. Будет осуществлён выход", "Критическая ошибка", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            Close();
        }

        private void showCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = !passwordTextBox.UseSystemPasswordChar;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            CaptchaValidate();

            try
            {
                var login = loginTextBox.Text.Trim();
                var password = passwordTextBox.Text.Trim();
                if (login == string.Empty || password == string.Empty)
                    throw new InvalidOperationException("Заполните все необходимые поля для авторизации");

                loginButton.Enabled = false;
                if (DatabaseHelper.Auth(login, password))
                {
                    MessageBox.Show("Авторизация прошла успешно", "Успешно",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Hide();
                    new MainForm().ShowDialog();
                    Show();
                }
                else
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                loginButton.Enabled = true;
            }

            loginTextBox.Clear();
            passwordTextBox.Clear();
        }
    }
}
