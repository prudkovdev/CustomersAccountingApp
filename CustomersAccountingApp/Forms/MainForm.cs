using CustomersAccountingApp.Database;
using CustomersAccountingApp.Entities;
using CustomersAccountingApp.Utilities;
using DocumentFormat.OpenXml.Office.CustomUI;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace CustomersAccountingApp.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (!UserAuthEntity.IsAuth)
            {
                MessageBox.Show("Пользователь не авторизован. Будет осущёствлён выход", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
            }
            userInfoLabel.Text = UserAuthEntity.Info;
            if (UserAuthEntity.Role == "Администратор")
            {
                mainTabControl.SelectTab(2);
                individualsSplitContainer.Enabled = false;
                companyGroupBox.Enabled = false;
                companyTabControl.Enabled = false;

                CreateColumnsUsersDGV();
                RefreshUsersDGV();

                CreateColumnsBranchesDGV();
                RefreshBranchesDGV();
            }
            else
            {
                userGroupBox.Enabled = false;
                usersPanel.Enabled = false;

                branchesDGV.Enabled = false;
                branchesToolStrip.Enabled = false;

                CreateColumnsIndividualsDGV();
                RefreshIndividualsDGV();

                CreateColumnsCompaniesDGV();
                RefreshCompaniesDGV();
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // individuals
        private List<IndividualEntity> _individuals = new List<IndividualEntity>();
        private IndividualEntity _selectedIndividual = null;

        private int _indexToSelectIndividualsDGVRow = -1;
        private int _IndexToSelectIndividualsDGVRow
        {
            get { return _indexToSelectIndividualsDGVRow; }
            set
            {
                if (value < individualsDGV.Rows.Count && value >= 0)
                {
                    _indexToSelectIndividualsDGVRow = value;
                    individualsDGV.ClearSelection();
                    individualsDGV.Rows[value].Selected = true;
                    _selectedIndividual = individualsDGV.Rows[value].Tag as IndividualEntity;
                    FillFieldsIndividual(_selectedIndividual);
                    RefreshIndividualRelationshipsDGV();
                    RefreshIndAccountsDGV();
                }
            }
        }

        private void CreateColumnsIndividualsDGV()
        {
            individualsDGV.Columns.Add("lastName", "Фамилия");
            individualsDGV.Columns.Add("firstName", "Имя");
            individualsDGV.Columns.Add("middleName", "Отчество");
            individualsDGV.Columns.Add("gender", "Пол");
            individualsDGV.Columns.Add("birthDate", "Дата рождения");
            individualsDGV.Columns.Add("series", "Серия паспорта");
            individualsDGV.Columns.Add("number", "Номер паспорта");
            individualsDGV.Columns.Add("divisionCode", "Код подразделения");
            individualsDGV.Columns.Add("issueDate", "Дата выдачи");
            individualsDGV.Columns.Add("issuedBy", "Кем выдан");
            individualsDGV.Columns.Add("inn", "ИНН");
            individualsDGV.Columns.Add("phone", "Номер телефона");
            individualsDGV.Columns.Add("email", "Эл. почта");
            individualsDGV.Columns.Add("regAddress", "Адрес регистрации");
        }

        private void RefreshIndividualsDGV()
        {
            try { _individuals = DatabaseHelper.GetIndividuals(); }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            individualsDGV.Rows.Clear();
            foreach (var individual in _individuals)
            {
                if (!individual.IsDeleted)
                {
                    int index = individualsDGV.Rows.Add(
                        individual.LastName,
                        individual.FirstName,
                        individual.MiddleName,
                        individual.Gender ? "Ж" : "М",
                        individual.BirthDate.ToShortDateString(),
                        individual.Series,
                        individual.Number,
                        individual.DivisionCode,
                        individual.IssueDate.ToShortDateString(),
                        individual.IssuedBy,
                        individual.Inn,
                        individual.Phone,
                        individual.Email,
                        individual.RegAddress);

                    individualsDGV.Rows[index].Tag = individual;
                }
            }

            _IndexToSelectIndividualsDGVRow = 0;
        }

        private void RefreshIndividualRelationshipsDGV()
        {
            var individualRelationships = new List<string[]>();
            try
            {
                individualRelationships = DatabaseHelper.GetCustomerRelationships(_selectedIndividual.Id);
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            individualRelationshipsDGV.Rows.Clear();
            foreach (var indRels in individualRelationships)
                individualRelationshipsDGV.Rows.Add(
                    indRels[0],
                    indRels[1],
                    indRels[2],
                    indRels[3]);
        }

        private void FillFieldsIndividual(IndividualEntity individual)
        {
            firstNameTB.Text = individual.FirstName;
            lastNameTB.Text = individual.LastName;
            middleNameTB.Text = individual.MiddleName;
            if (individual.Gender) femaleRB.Checked = true; else maleRB.Checked = true;
            birthDateDTP.Value = individual.BirthDate;
            seriesMTB.Text = individual.Series;
            numberMTB.Text = individual.Number;
            divisionCodeMTB.Text = individual.DivisionCode;
            issueDateDTP.Value = individual.IssueDate;
            issuedByTB.Text = individual.IssuedBy;
            individualInnMTB.Text = individual.Inn;
            individualPhoneMTB.Text = individual.Phone;
            individualEmailMTB.Text = individual.Email;
            
            var split = individual.RegAddress.Split(',');
            individualRegionTB.Text = split[0].Trim();
            individualLocalityTB.Text = split[1].Trim();
            individualStreetTB.Text = split[2].Trim();
            individualHouseTB.Text = split[3].Trim();
            individualBuildingTB.Text = split[4].Trim();
            individualApartmentTB.Text = split[5].Trim();
        }

        private void ClearFieldsIndividual()
        {
            firstNameTB.Clear();
            lastNameTB.Clear();
            middleNameTB.Clear();
            maleRB.Checked = true;
            birthDateDTP.Value = DateTime.Now;
            seriesMTB.Clear();
            numberMTB.Clear();
            divisionCodeMTB.Clear();
            issueDateDTP.Value = DateTime.Now;
            issuedByTB.Clear();

            individualInnMTB.Clear();
            individualPhoneMTB.Clear();
            individualEmailMTB.Clear();
            individualRegionTB.Clear();
            individualLocalityTB.Clear();
            individualStreetTB.Clear();
            individualHouseTB.Clear();
            individualBuildingTB.Clear();
            individualApartmentTB.Clear();
        }

        private void individualsDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _IndexToSelectIndividualsDGVRow = e.RowIndex;
        }

        private void individualLastTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectIndividualsDGVRow--;
        }

        private void individualNextTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectIndividualsDGVRow++;
        }

        private void individualRefreshTSB_Click(object sender, EventArgs e)
        {
            RefreshIndividualsDGV();
        }

        private void individualSearchTSB_Click(object sender, EventArgs e)
        {
            var searchForm = new IndividualSearchForm();
            
            var result = searchForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                string[] input = searchForm.InputText.Split(' ');
                for (int i = 0; i < individualsDGV.Rows.Count; i++)
                {
                    var row = individualsDGV.Rows[i];
                    if (input.Length == 2)
                    {
                        if (((IndividualEntity)row.Tag).Series == input[0] &&
                            ((IndividualEntity)row.Tag).Number == input[1])
                        {
                            _IndexToSelectIndividualsDGVRow = i;
                            return;
                        }
                    }
                    else if (((IndividualEntity)row.Tag).Inn == input[0])
                    {
                        _IndexToSelectIndividualsDGVRow = i;
                        return;
                    }

                }

                MessageBox.Show("Клиент не найден", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void individialDeleteTSB_Click(object sender, EventArgs e)
        {
            if (_selectedIndividual != null)
            {
                var result = MessageBox.Show("Вы точно хотите завершить взаимоотношения с клиентом?", "Внимание",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        DatabaseHelper.DeleteCustomer(_selectedIndividual.Id);
                        MessageBox.Show("Клиент удалён успешно", "Уведомление",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        RefreshIndividualsDGV();
                    }
                }
            }
        }

        private void individualAddButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (
                    firstNameTB.Text.Trim() == string.Empty ||
                    middleNameTB.Text.Trim() == string.Empty ||
                    lastNameTB.Text.Trim() == string.Empty ||
                    seriesMTB.Text.Trim() == string.Empty ||
                    numberMTB.Text.Trim() == string.Empty ||
                    divisionCodeMTB.Text.Trim() == string.Empty ||
                    issuedByTB.Text.Trim() == string.Empty ||
                    individualRegionTB.Text.Trim() == string.Empty ||
                    individualLocalityTB.Text.Trim() == string.Empty ||
                    individualStreetTB.Text.Trim() == string.Empty ||
                    individualHouseTB.Text.Trim() == string.Empty)
                    throw new Exception("Одно или несколько из полей пусты");

                string regAddress = $"{individualRegionTB.Text}, " +
                    $"{individualLocalityTB.Text}, " +
                    $"{individualStreetTB.Text}, " +
                    $"{individualHouseTB.Text}, " +
                    $"{(individualBuildingTB.Text.Trim() != string.Empty ? individualBuildingTB.Text : "-")}, " +
                    $"{(individualApartmentTB.Text.Trim() != string.Empty ? individualApartmentTB.Text : "-")}";

                DatabaseHelper.InsertIndividual(new IndividualEntity
                {
                    FirstName = firstNameTB.Text.ToUpper(),
                    MiddleName = middleNameTB.Text.ToUpper(),
                    LastName = lastNameTB.Text.ToUpper(),
                    Gender = femaleRB.Checked,
                    BirthDate = birthDateDTP.Value,
                    Series = seriesMTB.Text,
                    Number = numberMTB.Text,
                    DivisionCode = divisionCodeMTB.Text,
                    IssueDate = issueDateDTP.Value,
                    IssuedBy = issuedByTB.Text.ToUpper(),
                    Inn = individualInnMTB.Text,
                    Phone = individualPhoneMTB.Text,
                    Email = individualEmailMTB.Text,
                    RegAddress = regAddress.ToUpper()
                });

                MessageBox.Show("Клиент добавлен успешно", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshIndividualsDGV();
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void individualEditButton_Click(object sender, EventArgs e)
        {
            if (_selectedIndividual != null)
            {
                try
                {
                    if (
                        firstNameTB.Text.Trim() == string.Empty ||
                        middleNameTB.Text.Trim() == string.Empty ||
                        lastNameTB.Text.Trim() == string.Empty ||
                        seriesMTB.Text.Trim() == string.Empty ||
                        numberMTB.Text.Trim() == string.Empty ||
                        divisionCodeMTB.Text.Trim() == string.Empty ||
                        issuedByTB.Text.Trim() == string.Empty ||
                        individualRegionTB.Text.Trim() == string.Empty ||
                        individualLocalityTB.Text.Trim() == string.Empty ||
                        individualStreetTB.Text.Trim() == string.Empty ||
                        individualHouseTB.Text.Trim() == string.Empty)
                        throw new Exception("Одно или несколько из полей пусты");

                    string regAddress = $"{individualRegionTB.Text}, " +
                        $"{individualLocalityTB.Text}, " +
                        $"{individualStreetTB.Text}, " +
                        $"{individualHouseTB.Text}, " +
                        $"{(individualBuildingTB.Text.Trim() != string.Empty ? individualBuildingTB.Text : "-")}, " +
                        $"{(individualApartmentTB.Text.Trim() != string.Empty ? individualApartmentTB.Text : "-")}";

                    DatabaseHelper.UpdateIndividual(new IndividualEntity
                    {
                        Id = _selectedIndividual.Id,
                        FirstName = firstNameTB.Text.ToUpper(),
                        MiddleName = middleNameTB.Text.ToUpper(),
                        LastName = lastNameTB.Text.ToUpper(),
                        Gender = femaleRB.Checked,
                        BirthDate = birthDateDTP.Value,
                        Series = seriesMTB.Text,
                        Number = numberMTB.Text,
                        DivisionCode = divisionCodeMTB.Text,
                        IssueDate = issueDateDTP.Value,
                        IssuedBy = issuedByTB.Text.ToUpper(),
                        Inn = individualInnMTB.Text,
                        Phone = individualPhoneMTB.Text,
                        Email = individualEmailMTB.Text,
                        RegAddress = regAddress.ToUpper()
                    });

                    MessageBox.Show("Данные клиента изменены успешно", "Уведомление",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshIndividualsDGV();
                }
                catch (SqlException)
                {
                    MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void individualClearButton_Click(object sender, EventArgs e)
        {
            ClearFieldsIndividual();
        }

        private void individualRelationshipsRefreshTSB_Click(object sender, EventArgs e)
        {
            RefreshIndividualRelationshipsDGV();
        }

        private void individualDocFormateTSB_Click(object sender, EventArgs e)
        {
            string documentsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
            if (!Directory.Exists(documentsPath))
                Directory.CreateDirectory(documentsPath);

            bool isSuccess = DocumentFormation.CreateIndividualDocument(_selectedIndividual, documentsPath);
            if (isSuccess)
            {
                MessageBox.Show("Анкета успешно сформирована", "Уведомление", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(documentsPath);
            }
        }

        private void indOpenAccountTSB_Click(object sender, EventArgs e)
        {
            new OpenAccountDialog(_selectedIndividual).ShowDialog();
        }

        // individual accounts
        private List<string[]> _indAccounts;
        private string[] _selectedIndAcc;

        public void RefreshIndAccountsDGV()
        {
            try { _indAccounts = DatabaseHelper.GetIndividualAccounts(_selectedIndividual.Id); }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            indAccountsDGV.Rows.Clear();
            foreach (var ind_acc in _indAccounts)
            {
                int index = indAccountsDGV.Rows.Add(
                    ind_acc[1],
                    ind_acc[2],
                    ind_acc[3],
                    ind_acc[4],
                    ind_acc[5]);

                indAccountsDGV.Rows[index].Tag = ind_acc;
            }
            indAccountsDGV_CellClick(null, new DataGridViewCellEventArgs(0, 0));
        }

        private void indAccountsRefresh_Click(object sender, EventArgs e)
        {
            RefreshIndAccountsDGV();
        }

        private void indAccountsDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                indAccountsDGV.Rows[e.RowIndex].Selected = true;
                string[] ind_acc = (string[])indAccountsDGV.Rows[e.RowIndex].Tag;
                _selectedIndAcc = ind_acc;

                if (ind_acc[3] == "RUB")
                {
                    indDepositCashBtn.Enabled = true;
                    indWithdrawCashBtn.Enabled = true;
                }
                else
                {
                    indDepositCashBtn.Enabled = false;
                    indWithdrawCashBtn.Enabled = false;
                }
            }
        }

        private void indAccBlockButton_Click(object sender, EventArgs e)
        {
            if (_selectedIndAcc != null)
            {
                if (_selectedIndAcc[5] != "CLOSED")
                {
                    int id = Convert.ToInt32(_selectedIndAcc[0]);
                    if (_selectedIndAcc[5] == "ACTIVE")
                    {
                        DatabaseHelper.UpdateProductStatus(id, "BLOCKED");
                        MessageBox.Show("Счёт успешно заблокирован", "Уведомление",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        DatabaseHelper.UpdateProductStatus(id, "ACTIVE");
                        MessageBox.Show("Счёт успешно разблокирован", "Уведомление",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    RefreshIndAccountsDGV();
                }
                else
                    MessageBox.Show("Счёт закрыт. Операция прервана", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void indAccCloseButton_Click(object sender, EventArgs e)
        {
            if (_selectedIndAcc != null)
            {
                if (_selectedIndAcc[5] == "ACTIVE")
                {
                    int id = Convert.ToInt32(_selectedIndAcc[0]);
                    DatabaseHelper.UpdateProductStatus(id, "CLOSED");
                    MessageBox.Show("Счёт успешно закрыт", "Уведомление",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshIndAccountsDGV();
                }
            }
        }

        private void indDepositCashBtn_Click(object sender, EventArgs e)
        {
            var form = new DWCashForm();
            var result = form.ShowDialog();
            if (result == DialogResult.OK)
            {
                int accountId = Convert.ToInt32(_selectedIndAcc[0]);
                decimal amount = form.Amount;
                if (amount > 0)
                {
                    try
                    {
                        if (DatabaseHelper.DepositCash(accountId, amount, UserAuthEntity.Id))
                            MessageBox.Show("Внесение произошло успешно", string.Empty,
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Произошла ошибка. Транзакция отменена", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);

                        RefreshIndAccountsDGV();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void indWithdrawCashBtn_Click(object sender, EventArgs e)
        {
            var form = new DWCashForm();
            var result = form.ShowDialog();
            if (result == DialogResult.OK)
            {
                int accountId = Convert.ToInt32(_selectedIndAcc[0]);
                decimal amount = form.Amount;
                try
                {
                    if (DatabaseHelper.WithdrawCash(accountId, amount, UserAuthEntity.Id))
                        MessageBox.Show("Выдача произошла успешно", string.Empty,
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Произошла ошибка. Транзакция отменена", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                    RefreshIndAccountsDGV();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void indAccIntTransferBtn_Click(object sender, EventArgs e)
        {
            if (_selectedIndAcc == null) return;
            else if (_selectedIndAcc[5] == "BLOCKED" || _selectedIndAcc[5] == "CLOSED")
            {
                MessageBox.Show("Счёт закрыт или заблокирован", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

                new InternalTransferForm(Convert.ToInt32(_selectedIndAcc[0]), _selectedIndividual.Id).ShowDialog();
            RefreshIndAccountsDGV();
        }

        // companies
        private List<CompanyEntity> _companies;
        private CompanyEntity _selectedCompany = null;

        private int _indexToSelectCompaniesDGVRow = -1;
        private int _IndexToSelectCompaniesDGVRow
        {
            get { return _indexToSelectCompaniesDGVRow; }
            set
            {
                if (value < companiesDGV.Rows.Count && value >= 0)
                {
                    _indexToSelectCompaniesDGVRow = value;
                    companiesDGV.ClearSelection();
                    companiesDGV.Rows[value].Selected = true;
                    _selectedCompany = companiesDGV.Rows[value].Tag as CompanyEntity;
                    FillFieldsCompany(_selectedCompany);
                    RefreshCompanyRelationshipsDGV();
                }
            }
        }

        private void CreateColumnsCompaniesDGV()
        {
            companiesDGV.Columns.Add("fullName", "Полное наименование");
            companiesDGV.Columns.Add("shortName", "Краткое наименование");
            companiesDGV.Columns.Add("regDate", "Дата регистрации");
            companiesDGV.Columns.Add("regNumber", "ОГРН");
            companiesDGV.Columns.Add("kpp", "КПП");
            companiesDGV.Columns.Add("inn", "ИНН");
            companiesDGV.Columns.Add("phone", "Номер телефона");
            companiesDGV.Columns.Add("email", "Эл. почта");
            companiesDGV.Columns.Add("regAddress", "Адрес регистрации");
        }

        private void RefreshCompaniesDGV()
        {
            try { _companies = DatabaseHelper.GetCompanies(); }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            companiesDGV.Rows.Clear();
            foreach (var company in _companies)
                if (!company.IsDeleted)
                {
                    int index = companiesDGV.Rows.Add(
                        company.FullName,
                        company.ShortName,
                        company.RegDate.ToShortDateString(),
                        company.RegNumber,
                        company.Kpp,
                        company.Inn,
                        company.Phone,
                        company.Email,
                        company.RegAddress);

                    companiesDGV.Rows[index].Tag = company;
                }

            _IndexToSelectCompaniesDGVRow = 0;
        }

        private void RefreshCompanyRelationshipsDGV()
        {
            var companyRelationships = new List<string[]>();
            try
            {
                companyRelationships = DatabaseHelper.GetCustomerRelationships(_selectedCompany.Id);
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            companyRelationshipsDGV.Rows.Clear();
            foreach (var comRels in companyRelationships)
                companyRelationshipsDGV.Rows.Add(
                    comRels[0],
                    comRels[1],
                    comRels[2],
                    comRels[3]);
        }

        private void FillFieldsCompany(CompanyEntity company)
        {
            fullNameTB.Text = company.FullName;
            shortNameTB.Text = company.ShortName;
            regDateDTP.Value = company.RegDate;
            ogrnMTB.Text = company.RegNumber;
            kppMTB.Text = company.Kpp;
            companyInnMTB.Text = company.Inn;
            companyPhoneMTB.Text = company.Phone;
            companyEmailTB.Text = company.Email;

            var split = company.RegAddress.Split(',');
            companyRegionTB.Text = split[0].Trim();
            companyLocalityTB.Text = split[1].Trim();
            companyStreetTB.Text = split[2].Trim();
            companyHouseTB.Text = split[3].Trim();
            companyBuildingTB.Text = split[4].Trim();
        }

        private void ClearFieldsCompany()
        {
            fullNameTB.Clear();
            shortNameTB.Clear();
            regDateDTP.Value = DateTime.Now;
            ogrnMTB.Clear();
            kppMTB.Clear();
            companyInnMTB.Clear();
            companyPhoneMTB.Clear();
            companyEmailTB.Clear();

            companyRegionTB.Clear();
            companyLocalityTB.Clear();
            companyStreetTB.Clear();
            companyHouseTB.Clear();
            companyBuildingTB.Clear();
        }

        private void companiesDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _IndexToSelectCompaniesDGVRow = e.RowIndex;
        }

        private void companyLastTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectCompaniesDGVRow--;
        }

        private void companyNextTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectCompaniesDGVRow++;
        }

        private void companiesRefreshTSB_Click(object sender, EventArgs e)
        {
            RefreshCompaniesDGV();
        }

        private void companySearchTSB_Click(object sender, EventArgs e)
        {
            var searchForm = new CompanySearchForm();

            var result = searchForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                string input = searchForm.InputText;
                for (int i = 0; i < companiesDGV.Rows.Count; i++)
                {
                    var row = companiesDGV.Rows[i];
                    if (input.Length == 13)
                    {
                        if (((CompanyEntity)row.Tag).RegNumber == input)
                        {
                            _IndexToSelectCompaniesDGVRow = i;
                            return;
                        }
                    }
                    else if (input.Length == 10)
                    {
                        if (((CompanyEntity)row.Tag).Inn == input)
                        {
                            _IndexToSelectCompaniesDGVRow = i;
                            return;
                        }
                    }
                }

                MessageBox.Show("Клиент не найден", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void companyDeleteTSB_Click(object sender, EventArgs e)
        {
            if (_selectedCompany != null)
            {
                var result = MessageBox.Show("Вы точно хотите завершить взаимоотношения с клиентом?", "Внимание",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        DatabaseHelper.DeleteCustomer(_selectedCompany.Id);
                        MessageBox.Show("Клиент удалён успешно", "Уведомление",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        RefreshCompaniesDGV();
                    }
                }
            }
        }

        private void companyAddButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (fullNameTB.Text.Trim() == string.Empty ||
                    shortNameTB.Text.Trim() == string.Empty ||
                    ogrnMTB.Text.Trim() == string.Empty ||
                    kppMTB.Text.Trim() == string.Empty ||
                    companyRegionTB.Text.Trim() == string.Empty ||
                    companyLocalityTB.Text.Trim() == string.Empty ||
                    companyStreetTB.Text.Trim() == string.Empty ||
                    companyHouseTB.Text.Trim() == string.Empty)
                    throw new Exception("Одно или несколько из полей пусты");

                string regAddress = $"{companyRegionTB.Text}, " +
                    $"{companyLocalityTB.Text}, " +
                    $"{companyStreetTB.Text}, " +
                    $"{companyHouseTB.Text}, " +
                    $"{(companyBuildingTB.Text.Trim() != string.Empty ? companyBuildingTB.Text : "-")}";

                DatabaseHelper.InsertCompany(new CompanyEntity
                {
                    FullName = fullNameTB.Text.ToUpper(),
                    ShortName = shortNameTB.Text.ToUpper(),
                    RegDate = regDateDTP.Value,
                    RegNumber = ogrnMTB.Text,
                    Kpp = kppMTB.Text,
                    Inn = companyInnMTB.Text,
                    Phone = companyPhoneMTB.Text,
                    Email = companyEmailTB.Text,
                    RegAddress = regAddress.ToUpper()
                });

                MessageBox.Show("Клиент добавлен успешно", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshCompaniesDGV();
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void companyEditButton_Click(object sender, EventArgs e)
        {
            if (_selectedCompany != null)
            {
                try
                {
                    if (fullNameTB.Text.Trim() == string.Empty ||
                        shortNameTB.Text.Trim() == string.Empty ||
                        ogrnMTB.Text.Trim() == string.Empty ||
                        kppMTB.Text.Trim() == string.Empty ||
                        companyRegionTB.Text.Trim() == string.Empty ||
                        companyLocalityTB.Text.Trim() == string.Empty ||
                        companyStreetTB.Text.Trim() == string.Empty ||
                        companyHouseTB.Text.Trim() == string.Empty)
                        throw new Exception("Одно или несколько из полей пусты");

                    string regAddress = $"{companyRegionTB.Text}, " +
                        $"{companyLocalityTB.Text}, " +
                        $"{companyStreetTB.Text}, " +
                        $"{companyHouseTB.Text}, " +
                        $"{(companyBuildingTB.Text.Trim() != string.Empty ? companyBuildingTB.Text : "-")}";

                    DatabaseHelper.UpdateCompany(new CompanyEntity
                    {
                        Id = _selectedCompany.Id,
                        FullName = fullNameTB.Text.ToUpper(),
                        ShortName = shortNameTB.Text.ToUpper(),
                        RegDate = regDateDTP.Value,
                        RegNumber = ogrnMTB.Text,
                        Kpp = kppMTB.Text,
                        Inn = companyInnMTB.Text,
                        Phone = companyPhoneMTB.Text,
                        Email = companyEmailTB.Text,
                        RegAddress = regAddress
                    });

                    MessageBox.Show("Клиент изменён успешно", "Уведомление",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshCompaniesDGV();
                }
                catch (SqlException)
                {
                    MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void companyClearButton_Click(object sender, EventArgs e)
        {
            ClearFieldsCompany();
        }

        private void companyRelationshipsRefreshTSB_Click(object sender, EventArgs e)
        {
            RefreshCompanyRelationshipsDGV();
        }

        private void companyDocFormateTSB_Click(object sender, EventArgs e)
        {
            string documentsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
            if (!Directory.Exists(documentsPath))
                Directory.CreateDirectory(documentsPath);

            bool isSuccess = DocumentFormation.CreateCompanyDocument(_selectedCompany, documentsPath);
            if (isSuccess)
            {
                MessageBox.Show("Анкета успешно сформирована", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(documentsPath);
            }
        }

        private void comOpenAccountTSB_Click(object sender, EventArgs e)
        {
            new OpenAccountDialog(_selectedCompany).ShowDialog();
        }

        // users
        private List<UserEntity> _users;
        private UserEntity _selectedUser = null;

        private int _indexToSelectUsersDGV = -1;
        private int _IndexToSelectUsersDGV
        {
            get { return _indexToSelectUsersDGV; }
            set
            {
                if (value < usersDGV.Rows.Count && value >= 0)
                {
                    _indexToSelectUsersDGV = value;
                    usersDGV.ClearSelection();
                    usersDGV.Rows[value].Selected = true;
                    _selectedUser = usersDGV.Rows[value].Tag as UserEntity;
                    FillFieldsUser(_selectedUser);
                }
                else 
                {
                    _selectedUser = null;
                    _indexToSelectUsersDGV = -1;
                    ClearFieldsUser();
                }
            }
        }

        private void CreateColumnsUsersDGV()
        {
            usersDGV.Columns.Add("EmployeeFullName", "ФИО сотрудника");
            usersDGV.Columns.Add("Login", "Логин");
            usersDGV.Columns.Add("Role", "Роль (должность)");
            usersDGV.Columns.Add("IsBlocked", "Заблокирован?");
        }

        private void RefreshUsersDGV()
        {
            try { _users = DatabaseHelper.GetUsers(); }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            usersDGV.Rows.Clear();
            foreach (var user in _users)
            {
                int index = usersDGV.Rows.Add(
                        user.EmployeeFullName,
                        user.Login,
                        user.Role,
                        user.IsBlocked ? "Да" : "Нет");

                usersDGV.Rows[index].Tag = user;
            }

            _IndexToSelectUsersDGV = 0;
        }

        private void RefreshUsersDGV(List<UserEntity> users)
        {
            usersDGV.Rows.Clear();
            foreach (var user in users)
            {
                int index = usersDGV.Rows.Add(
                        user.EmployeeFullName,
                        user.Login,
                        user.Role,
                        user.IsBlocked ? "Да" : "Нет");

                usersDGV.Rows[index].Tag = user;
            }

            _IndexToSelectUsersDGV = 0;
        }

        private void FillFieldsUser(UserEntity user)
        {
            employeeFullNameTB.Text = user.EmployeeFullName;
            loginTB.Text = user.Login;
            roleCB.Text = user.Role;
        }

        private void ClearFieldsUser()
        {
            employeeFullNameTB.Clear();
            loginTB.Clear();
            roleCB.Text = roleCB.Items[0].ToString();
        }

        private void usersDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _IndexToSelectUsersDGV = e.RowIndex;
        }

        private void userLastTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectUsersDGV--;
        }

        private void userNextTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectUsersDGV++;
        }

        private void usersRefreshTSB_Click(object sender, EventArgs e)
        {
            RefreshUsersDGV();
        }

        private void userBlockUnblockTSB_Click(object sender, EventArgs e)
        {
            if (_selectedUser != null)
            {
                if (_selectedUser.Id != UserAuthEntity.Id)
                {
                    var result = MessageBox.Show("Вы точно хотите заблокировать/разблокировать пользователя?", "Внимание",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            if (!_selectedUser.IsBlocked)
                            {
                                DatabaseHelper.BlockUser(_selectedUser.Id);
                                MessageBox.Show("Пользователь успешно заблокирован", "Уведомление",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                DatabaseHelper.UnblockUser(_selectedUser.Id);
                                MessageBox.Show("Пользователь успешно разблокирован", "Уведомление",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (SqlException)
                        {
                            MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        finally
                        {
                            RefreshUsersDGV();
                        }
                    }
                }
                else
                    MessageBox.Show("Операция прервана", "Отклонено",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void userSearchTSTB_TextChanged(object sender, EventArgs e)
        {
            string input = userSearchTSTB.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                RefreshUsersDGV();
                return;
            }

            var filteredUsers = _users.Where(user =>
                user.EmployeeFullName.StartsWith(input, StringComparison.OrdinalIgnoreCase) ||
                user.Login.StartsWith(input, StringComparison.OrdinalIgnoreCase)).ToList();

            RefreshUsersDGV(filteredUsers);
        }

        private void userAddButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (employeeFullNameTB.Text.Trim() == string.Empty ||
                    loginTB.Text.Trim() == string.Empty ||
                    passwordTB.Text.Trim() == string.Empty ||
                    roleCB.Text.Trim() == string.Empty)
                    throw new Exception("Одно или несколько из полей пусты");

                DatabaseHelper.InsertUser(new UserEntity
                {
                    EmployeeFullName = employeeFullNameTB.Text,
                    Login = loginTB.Text,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordTB.Text),
                    Role = roleCB.Text
                });

                MessageBox.Show("Пользователь добавлен успешно", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshUsersDGV();
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void userEditButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (employeeFullNameTB.Text.Trim() == string.Empty ||
                    loginTB.Text.Trim() == string.Empty ||
                    passwordTB.Text.Trim() == string.Empty ||
                    roleCB.Text.Trim() == string.Empty)
                    throw new Exception("Одно или несколько из полей пусты");

                DatabaseHelper.UpdateUser(new UserEntity
                {
                    Id = _selectedUser.Id,
                    EmployeeFullName = employeeFullNameTB.Text,
                    Login = loginTB.Text,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordTB.Text),
                    Role = roleCB.Text
                });

                MessageBox.Show("Пользователь добавлен успешно", "Уведомление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshUsersDGV();
            }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void userClearButton_Click(object sender, EventArgs e)
        {
            ClearFieldsUser();
        }

        // branches
        private List<BranchEntity> _branches;
        private BranchEntity _selectedBranch;

        private int _indexToSelectBranchesDGV = -1;
        private int _IndexToSelectBranchesDGV
        {
            get { return _indexToSelectBranchesDGV; }
            set
            {
                if (value < branchesDGV.Rows.Count && value >= 0)
                {
                    _indexToSelectBranchesDGV = value;
                    branchesDGV.ClearSelection();
                    branchesDGV.Rows[value].Selected = true;
                    _selectedBranch = branchesDGV.Rows[value].Tag as BranchEntity;
                }
                else
                {
                    _selectedBranch = null;
                    _indexToSelectBranchesDGV = -1;
                }
            }
        }

        private void CreateColumnsBranchesDGV()
        {
            branchesDGV.Columns.Add("name", "Наименование отдела");
            branchesDGV.Columns.Add("bik", "БИК");
            branchesDGV.Columns.Add("corr_acc", "Корреспондентский счёт");
        }

        private void RefreshBranchesDGV()
        {
            try { _branches = DatabaseHelper.GetBranches(); }
            catch (SqlException)
            {
                MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            branchesDGV.Rows.Clear();
            foreach (var branch in _branches)
            {
                int index = branchesDGV.Rows.Add(
                    branch.Name,
                    branch.Bik,
                    branch.CorrAcc);

                branchesDGV.Rows[index].Tag = branch;
            }

            _IndexToSelectBranchesDGV = 0;
        }

        private void RefreshBranchesDGV(List<BranchEntity> branches)
        {
            branchesDGV.Rows.Clear();
            foreach (var branch in branches)
            {
                int index = branchesDGV.Rows.Add(
                    branch.Name,
                    branch.Bik,
                    branch.CorrAcc);

                branchesDGV.Rows[index].Tag = branch;
            }

            _IndexToSelectBranchesDGV = 0;
        }

        private void branchesDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _IndexToSelectBranchesDGV = e.RowIndex;
        }

        private void branchLastTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectBranchesDGV--;
        }

        private void branchNextTSB_Click(object sender, EventArgs e)
        {
            _IndexToSelectBranchesDGV++;
        }

        private void branchesRefreshTSB_Click(object sender, EventArgs e)
        {
            RefreshBranchesDGV();
        }

        private void branchSearchTSTB_TextChanged(object sender, EventArgs e)
        {
            string input = branchSearchTSTB.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                RefreshBranchesDGV();
                return;
            }

            var filteredBranches = _branches.Where(branch =>
                branch.Name.StartsWith(input, StringComparison.OrdinalIgnoreCase) ||
                branch.Bik.StartsWith(input, StringComparison.OrdinalIgnoreCase)).ToList();

            RefreshBranchesDGV(filteredBranches);
        }

        private void branchCurrentTSB_Click(object sender, EventArgs e)
        {
            if (_selectedBranch != null)
            {
                try
                {
                    CurrentBranchEntity.Id = _selectedBranch.Id;
                    CurrentBranchEntity.Name = _selectedBranch.Name;
                    CurrentBranchEntity.Bik = _selectedBranch.Bik;

                    using (var writer = new StreamWriter("bik.txt", false))
                        writer.WriteLine(_selectedBranch.Bik);

                    MessageBox.Show("Отделение успешно сделана текущей", "Уведомление", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
