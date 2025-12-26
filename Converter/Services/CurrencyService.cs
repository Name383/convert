using System.Collections.ObjectModel;
using Converter.Models;
using Flurl.Http;
using System.Text.Json;

namespace Converter.Services
{
    ///сервис для получения курсо валют с апи центрального банка России
    ///реализует кэширование (и поиск ближайшей доступной даты)
    public class CurrencyService
    {
        ///папка для хранения кэшированных данных о курсах валют
        private static readonly string CacheFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), 
            "ConverterCache");

        ///максимальное колво дней для поиска ближайшей доступной даты
        private const int MaxDaysToSearch = 30;

        ///получает курсы валют на указанную дату
        ///(если курсы не найдены на указанную дату, ищет ближайшую доступную дату (двигаясь назад))
        ///name="date">Запрашиваемая дата
        ///кортеж: коллекция валют и фактическая дата, на которую найдены курсы
        public static async Task<(ObservableCollection<Valute>? Currencies, DateTime ActualDate)> GetCurrencyRatesAsync(DateTime date)
        {
            //нормализуем дату (убирая время)
            date = date.Date;
            var originalDate = date;
            var dateKey = date.ToString("yyyy-MM-dd");
            var cacheFile = Path.Combine(CacheFolder, $"{dateKey}.json");

            //проверим кэш для запрошенной даты
            if (File.Exists(cacheFile))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(cacheFile);
                    var cached = JsonSerializer.Deserialize<CachedData>(json);
                    if (cached != null && cached.Currencies != null && cached.Currencies.Count > 0)
                    {
                        //возвращает данные из кэша
                        return (new ObservableCollection<Valute>(cached.Currencies), cached.ActualDate);
                    }
                }
                catch 
                {
                    //если ошибка чтения кэша, продолжаем загрузк с сервера
                }
            }

            var currencies = new ObservableCollection<Valute>();
            int daysSearched = 0;

            //ищем курсы, двигаясь назад по дням( если на запрошенную дату курсов нет)
            while (currencies.Count == 0 && daysSearched < MaxDaysToSearch)
            {
                try
                {
                    string url;
                    //для сегодняшней или будущей даты использует актуальный урл
                    if (date >= DateTime.Today)
                    {
                        url = "https://www.cbr-xml-daily.ru/daily_json.js";
                        date = DateTime.Today;
                    }
                    else
                    {
                        //для прошлых дат используем архивный урл
                        url = $"https://www.cbr-xml-daily.ru/archive/{date.Year}/{date.Month:D2}/{date.Day:D2}/daily_json.js";
                    }

                    //загружаем данные с апи
                    var res = await url.GetJsonAsync<CurrencyResponse>();

                    if (res != null && res.Valute != null && res.Valute.Count > 0)
                    {
                        //добавляем все валюты из ответа
                        foreach (var valute in res.Valute.Values)
                        {
                            currencies.Add(valute);
                        }

                        //добавляем российский рубль (как базовую валюту)
                        currencies.Add(new Valute
                        {
                            CharCode = "RUB",
                            Name = "Российский рубль",
                            Nominal = 1,
                            Value = 1
                        });

                        //сохраняем в кэш для ускорения последующих запросов
                        try
                        {
                            Directory.CreateDirectory(CacheFolder);
                            var cacheData = new CachedData
                            {
                                Currencies = currencies.ToList(),
                                ActualDate = date
                            };
                            var jsonToSave = JsonSerializer.Serialize(cacheData);
                            await File.WriteAllTextAsync(cacheFile, jsonToSave);
                        }
                        catch 
                        {
                            //если не удалось сохранить кэш, продолжаем работу
                        }

                        //возвращаем найденные курсы и фактическую дату
                        return (currencies, date);
                    }
                }
                catch (FlurlHttpException ex) when (ex.StatusCode == 404)
                {
                    //если курсы не найдены на эту дату, переходим к предыдущему дню
                    date = date.AddDays(-1);
                    daysSearched++;
                }
                catch 
                {
                    //при других ошибках также пробуем предыдущий день
                    date = date.AddDays(-1);
                    daysSearched++;
                }
            }

            //если не удалось найти курсы, возвращаем нулл
            return (null, originalDate);
        }

        ///внутренний класс (для хранения кэшированных данных)
        private class CachedData
        {
            ///Список валют
            public List<Valute>? Currencies { get; set; }

            ///фактическая дата, на которую найдены курсы
            public DateTime ActualDate { get; set; }
        }
    }
}