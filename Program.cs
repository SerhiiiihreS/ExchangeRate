/* Д.З. Реалізувати відображення курсу валют на задану дату
 * Дату вводить користувач (у зручному форматі)
 * Дані взяти з https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?date=20200302&json
 * (відомості про дату - 8 цифр без розривів)
 * Додати можливість фільтру - задати лише ті валюти, які цікавлять
 * -----------
 * Курси валют
 * Які валюти виводити (порожній ввід - усі)
 * > USD EUR
 * На яку дату?
 * > 20.12.2024
 * 
 * Курси валют на 20.12.2024:
 * EUR (Євро) 43,5114
 * USD (Долар США) 41,8761
 * 
 * *** додати можливість сортування
 * Впорядкувати:
 * 1 - за назвою (зростання)
 * 2 - за назвою (спадання)
 * 3 - за курсом (зростання)
 * 4 - за курсом (спадання)
 * 0 - вихід
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    private const string ApiBaseUrl = "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?date=20200302&json";

    private static readonly HttpClient httpClient = new HttpClient();

    static async Task Main(string[] args)
    {
        while (true)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("--- Курсы валют ---");
            Console.Write("На какую дату? (в формате ДД.ММ.ГГГГ, например 20.12.2024, или 'выход' для завершения): ");
            string dateInput = Console.ReadLine();

            if (dateInput?.ToLower() == "выход") break;

            if (!DateTime.TryParseExact(dateInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime selectedDate))
            {
                Console.WriteLine("Неверный формат даты. Попробуйте снова.");
                continue;
            }

            string formattedDate = selectedDate.ToString("yyyyMMdd");
            string requestUrl = $"{ApiBaseUrl}?date={formattedDate}&json";

            try
            {
                var rates = await FetchExchangeRatesAsync(requestUrl);

                Console.Write("Какие валюты выводить? (введите коды через пробел, например USD EUR, или оставьте пустым для всех): ");
                string filterInput = Console.ReadLine();
                List<string> filterCurrencies = string.IsNullOrWhiteSpace(filterInput)
                    ? new List<string>()
                    : filterInput.ToUpper().Split(' ').ToList();

                if (filterCurrencies.Any())
                {
                    rates = rates.Where(r => filterCurrencies.Contains(r.Cc)).ToList();
                }

                if (!rates.Any())
                {
                    Console.WriteLine("Нет данных для выбранных валют или даты.");
                    continue;
                }

                while (true)
                {
                    Console.WriteLine("\nВпорядковать:");
                    Console.WriteLine("1 - за назвою (зростання)");
                    Console.WriteLine("2 - за назвою (спадання)");
                    Console.WriteLine("3 - за курсом (зростання)");
                    Console.WriteLine("4 - за курсом (спадання)");
                    Console.WriteLine("0 - назад в меню даты/фильтра");
                    Console.Write("Выберите опцию сортировки: ");
                    string sortInput = Console.ReadLine();

                    if (sortInput == "0") break;

                    var sortedRates = SortRates(rates, sortInput);

                    Console.WriteLine($"\nКурсы валют на {selectedDate:dd.MM.yyyy}:");
                    foreach (var rate in sortedRates)
                    {
                        Console.WriteLine($"{rate.Cc} ({rate.Txt}) {rate.Rate:F4}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }
    }

    private static async Task<List<ExchangeRate>> FetchExchangeRatesAsync(string url)
    {
        HttpResponseMessage response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        string jsonResponse = await response.Content.ReadAsStringAsync();

        var rates = JsonSerializer.Deserialize<List<ExchangeRate>>(jsonResponse);
        return rates ?? new List<ExchangeRate>();
    }

    private static IEnumerable<ExchangeRate> SortRates(List<ExchangeRate> rates, string sortOption)
    {
        switch (sortOption)
        {
            case "1":
                return rates.OrderBy(r => r.Txt);
            case "2":
                return rates.OrderByDescending(r => r.Txt);
            case "3":
                return rates.OrderBy(r => r.Rate);
            case "4":
                return rates.OrderByDescending(r => r.Rate);
            default:
                Console.WriteLine("Неверная опция сортировки. Сортировка не применена.");
                return rates;
        }
    }
}

public class ExchangeRate
{
    public int R030 { get; set; }
    public string Txt { get; set; }
    public decimal Rate { get; set; }
    public string Cc { get; set; }
    public DateTime ExchangeDate { get; set; }
}

