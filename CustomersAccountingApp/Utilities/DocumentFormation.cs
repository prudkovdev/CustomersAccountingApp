using CustomersAccountingApp.Database;
using CustomersAccountingApp.Entities;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CustomersAccountingApp.Utilities
{
    /// <summary>
    /// Класс для формирования документов на основе шаблонов .docx
    /// </summary>
    public static class DocumentFormation
    {
        /// <summary>
        /// Выполняет замену плейсхолдеров в шаблоне и сохраняет готовый документ
        /// </summary>
        /// <param name="templatePath">Путь к файлу-шаблону (.docx)</param>
        /// <param name="outputPath">Путь, куда сохранить готовый документ</param>
        /// <param name="placeholders">Словарь замен: ключ = плейсхолдер, значение = текст</param>
        /// <returns>true если успешно, иначе false</returns>
        public static bool FindAndReplace(string templatePath, string outputPath, Dictionary<string, string> placeholders)
        {
            if (!File.Exists(templatePath))
            {
                MessageBox.Show($"Шаблон не найден: {templatePath}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                File.Copy(templatePath, outputPath, true);

                using (WordprocessingDocument doc = WordprocessingDocument.Open(outputPath, true))
                {
                    var body = doc.MainDocumentPart.Document.Body;

                    // Собираем текст документа целиком для поиска плейсхолдеров
                    string fullText = body.InnerText;

                    // Для каждого плейсхолдера в словаре
                    foreach (var placeholder in placeholders)
                    {
                        // Находим все прогоны (Run), из которых нужно удалить плейсхолдер
                        var runs = body.Descendants<Run>()
                            .Where(run => run.InnerText.Contains(placeholder.Key))
                            .ToList();

                        foreach (var run in runs)
                        {
                            // Заменяем текст в этом прогоне
                            if (run.InnerText.Contains(placeholder.Key))
                            {
                                string newText = run.InnerText.Replace(placeholder.Key, placeholder.Value);
                                run.GetFirstChild<Text>().Text = newText;
                            }
                        }
                    }

                    doc.MainDocumentPart.Document.Save();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании документа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Формирует анкету для физического лица
        /// </summary>
        public static bool CreateIndividualDocument(IndividualEntity individual, string outputDirectory)
        {
            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "individual_template.docx");
            string outputPath = Path.Combine(outputDirectory, $"Анкета_ФЛ_{individual.LastName}_{individual.FirstName}_{DateTime.Now:yyyyMMdd_HHmmss}.docx");

            var split = individual.RegAddress.Split(',');
            string region = split[0].Trim();
            string locality = split[1].Trim();
            string street = split[2].Trim();
            string house = split[3].Trim();
            string building = split[4].Trim();
            string apartment = split[5].Trim();

            var placeholders = new Dictionary<string, string>
            {
                ["first_name"] = individual.FirstName,
                ["last_name"] = individual.LastName,
                ["middle_name"] = (!string.IsNullOrEmpty(individual.MiddleName) ? individual.MiddleName : ""),
                ["birth_date"] = individual.BirthDate.ToLongDateString(),
                ["series"] = individual.Series,
                ["number"] = individual.Number,
                ["issuedby"] = individual.IssuedBy,
                ["divisioncode"] = individual.DivisionCode,
                ["region"] = region,
                ["locality"] = locality,
                ["street"] = street,
                ["house"] = house,
                ["building"] = building,
                ["apartment"] = apartment,
                ["inn"] = (!string.IsNullOrEmpty(individual.Inn) ? individual.Inn : "нет"),
                ["phone"] = (individual.Phone.Length < 16 ? "нет" : individual.Phone),
                ["email"] = (!string.IsNullOrEmpty(individual.Email) ? individual.Email : "нет"),
                ["employee_full_name"] = UserAuthEntity.EmployeeFullName,
                ["role"] = UserAuthEntity.Role
            };

            return FindAndReplace(templatePath, outputPath, placeholders);
        }

        /// <summary>
        /// Формирует анкету для юридического лица
        /// </summary>
        public static bool CreateCompanyDocument(CompanyEntity company, string outputDirectory)
        {
            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "company_template.docx");

            string name = company.ShortName.Replace('"', ' ');
            name = name.Replace(' ', '_');
            string outputPath = Path.Combine(outputDirectory, $"Анкета_ЮЛ_{name}_{DateTime.Now:yyyyMMdd_HHmmss}.docx");

            var split = company.RegAddress.Split(',');
            string region = split[0].Trim();
            string locality = split[1].Trim();
            string street = split[2].Trim();
            string house = split[3].Trim();
            string building = split[4].Trim();

            var placeholders = new Dictionary<string, string>
            {
                ["full_name"] = company.FullName,
                ["short_name"] = company.ShortName,
                ["ogrn"] = company.RegNumber,
                ["INN"] = company.Inn,
                ["kpp"] = company.Kpp,
                ["reg_date"] = company.RegDate.ToLongDateString(),
                ["region"] = region,
                ["locality"] = locality,
                ["street"] = street,
                ["house"] = house,
                ["building"] = building,
                ["phone"] =  (company.Phone.Length < 16 ? "нет" : company.Phone),
                ["email"] = (!string.IsNullOrEmpty(company.Email) ? company.Email : "нет"),
                ["employeefullname"] = UserAuthEntity.EmployeeFullName,
                ["role"] = UserAuthEntity.Role
            };

            return FindAndReplace(templatePath, outputPath, placeholders);
        }

        /// <summary>
        /// Формирует анкету для юридического лица
        /// </summary>
        public static bool CreateIndividualAccountContract(AccountEntity account, string outputDirectory)
        {
            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "ind_acc_contract_template.docx");

            string number = account.AccountNumber;
            string outputPath = Path.Combine(outputDirectory, $"ДБС_{number}_{DateTime.Now:yyyyMMdd_HHmmss}.docx");

            var placeholders = DatabaseHelper.GetPlaceholders1(account.Id);

            return FindAndReplace(templatePath, outputPath, placeholders);
        }

        //public static bool CreateCompanyAccountContract(AccountEntity account, string outputDirectory)
        //{
        //    string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "ind_acc_contract_template.docx");

        //    string number = account.AccountNumber;
        //    string outputPath = Path.Combine(outputDirectory, $"ДБС_{number}_{DateTime.Now:yyyyMMdd_HHmmss}.docx");

        //    var placeholders = DatabaseHelper.GetPlaceholders2(account.Id);

        //    return FindAndReplace(templatePath, outputPath, placeholders);
        //}
    }
}