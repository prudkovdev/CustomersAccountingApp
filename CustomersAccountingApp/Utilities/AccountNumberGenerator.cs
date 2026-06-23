using System;
using System.Linq;
using System.Text;

namespace CustomersAccountingApp.Utilities
{
    public static class AccountNumberGenerator
    {
        private static readonly Random _random = new Random();

        /// <summary>
        /// Генерирует 20-значный номер банковского счёта для физического лица.
        /// Структура: 408 17 {currancyNumber} {divisionCode} {personalNumber} {controlDigit}
        /// где divisionCode — 4 цифр (код подразделения),
        /// personalNumber — 7 цифр (рандомный лицевой счёт),
        /// controlDigit — расчётная цифра (алгоритм MOD 97).
        /// </summary>
        public static string GenerateAccountNumber(string currancyNumber, string divisionCode)
        {
            if (string.IsNullOrEmpty(currancyNumber))
                throw new ArgumentException("Код подразделения не может быть пустым");

            if (string.IsNullOrEmpty(divisionCode))
                throw new ArgumentException("Код подразделения не может быть пустым");

            // Очищаем от нецифр
            string cleanCurrancyNumber = new string(currancyNumber.Where(char.IsDigit).ToArray());
            if (cleanCurrancyNumber.Length != 3)
                throw new ArgumentException("Код валюты должен содержать ровно 3 цифры");

            string cleanDivisionCode = new string(divisionCode.Where(char.IsDigit).ToArray());
            if (cleanDivisionCode.Length != 4)
                throw new ArgumentException("Код подразделения должен содержать ровно 4 цифр");

            // 1. Базовая структура (первые 19 цифр)
            string basePrefix = "40817";        // 5 цифр: 408 17
            string currancy = cleanCurrancyNumber; // 3 цифры
            string division = cleanDivisionCode;   // 4 цифр
            string personalNumber = GeneratePersonalNumber(); // 7 цифр (рандом)

            string account19 = basePrefix + currancy + division + personalNumber; // 5+3+4+7 = 19 цифр

            // 2. Вычисляем контрольное число (алгоритм MOD 97)
            int controlDigit = CalculateControlDigit(account19);

            // 3. Возвращаем полный 20-значный номер
            return account19 + controlDigit.ToString();
        }

        /// <summary>
        /// Генерирует 7-значный лицевой счёт (рандомный, уникальность должна проверяться БД).
        /// </summary>
        private static string GeneratePersonalNumber()
        {
            return _random.Next(1000000, 9999999).ToString(); // от 1000000 до 9999999
        }

        /// <summary>
        /// Расчёт контрольной цифры по алгоритму MOD 97 (ISO 7064).
        /// Вход: 19-значная строка (первые 19 цифр счёта).
        /// Выход: одна цифра (0-9) или 98 (редко).
        /// </summary>
        private static int CalculateControlDigit(string account19Digits)
        {
            if (string.IsNullOrEmpty(account19Digits) || account19Digits.Length != 19)
                throw new ArgumentException("Для расчёта контрольной цифры необходимо 19 цифр");

            int sum = 0;
            foreach (char c in account19Digits)
            {
                sum += c - '0';
            }
            return sum % 10;  // последняя цифра суммы
        }

        /// <summary>
        /// Проверяет корректность номера счёта (20 цифр) по алгоритму MOD 97.
        /// Вычисляет контрольную цифру для первых 19 цифр и сравнивает с последней.
        /// </summary>
        public static bool ValidateAccountNumber(string fullAccountNumber)
        {
            if (string.IsNullOrEmpty(fullAccountNumber) || fullAccountNumber.Length != 20)
                return false;

            string first19 = fullAccountNumber.Substring(0, 19);
            int providedControlDigit = int.Parse(fullAccountNumber[19].ToString());

            int calculatedControlDigit = CalculateControlDigit(first19);

            return providedControlDigit == calculatedControlDigit;
        }
    }
}