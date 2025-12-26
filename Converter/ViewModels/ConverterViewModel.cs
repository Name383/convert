using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Converter.Models;
using Converter.Services;

namespace Converter.ViewModels
{
    ///ViewModel для конвертера валют
    ///мввм паттерн
    public class ConverterViewModel : INotifyPropertyChanged
    {
        ///флаг для предотвращения циклических обновлений при пересчете значений
        private bool _isUpdating;

        ///флаг для предотвращения сохранения состояния (во время начальной загрузки
        private bool _isLoading;

        ///выбранная дата (дляполучения курсов валют)
        private DateTime date = DateTime.Today;

        ///коллекция доступных валют
        private ObservableCollection<Valute> currencies = new ObservableCollection<Valute>();

        ///значение в первой валюте (исходная валюта)
        private string v1 = "";

        ///значение во 2 валюте (целевая)
        private string v2 = "";

        ///выбранная исходная валюта
        private Valute? selectedInCode;

        ///выбранная целевая 
        private Valute? selectedOutCode;

        ///фактическая дата на которую найдены курсы
        private DateTime actualDate = DateTime.Today;

       

        ///инициализирует загрузку данных и восстановление сохраненного состояния
        public ConverterViewModel()
        {
            _isLoading = true;
            LoadAsync();
        }

       
        ///асинхронная загрузка данных и тд
        
        private async Task LoadAsync()
        {
            //восстанавливает сохраненные значения из Preferences
            Date = Preferences.Get("Date", DateTime.Today);
            Value1 = Preferences.Get("Value1", "");
            Value2 = Preferences.Get("Value2", "");

            //загружает курсы валют
            await LoadCurrencies();
            _isLoading = false;
        }
        ///выбранная дата для получения курсов валют
        ///(при изменении автоматически загружаются новые курсы)
        public DateTime Date
        {
            get { return date; }
            set
            {
                if (date != value)
                {
                    date = value;
                    //загружаем курсы для новой даты
                    LoadCurrencies();
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DateText));
                }
            }
        }
        ///текст с информацией о дате, на которую найдены курсы
        ///(показывает фактическую дату (если она отличается от запрошенной))
        public string DateText
        {
            get 
            { 
                if (actualDate != date)
                {
                    //если курс найден на другую дату, показывает это
                    return $"Курс на {date:dd MMMM yyyy} не найден. Показан курс на {actualDate:dd MMMM yyyy}";
                }
                return $"Курс на {actualDate:dd MMMM yyyy}";
            }
        }
        ///коллекция доступных валют для выбора
        public ObservableCollection<Valute> Currencies
        {
            get { return currencies; }
            set
            {
                if (currencies != value)
                {
                    currencies = value;
                    OnPropertyChanged();
                }
            }
        }
        ///значение в исходной валюте
        ///при изменении автоматически пересчитывается значение в целевой валюте
        public string Value1
        {
            get { return v1; }
            set
            {
                if (v1 != value)
                {
                    v1 = value;
                    OnPropertyChanged();
                    //пересчитываем значение во второй валюте
                    UpdateValue2FromValue1();
                }
            }
        }
        ///значение в целевой валюте
        ///в исходной автоматически
        public string Value2
        {
            get { return v2; }
            set
            {
                if (v2 != value)
                {
                    v2 = value;
                    OnPropertyChanged();
                    //пересчитывает значение в 1 валюте
                    UpdateValue1FromValue2();
                }
            }
        }
        ///вбранная исходная валюта (из которой конвертируем)
        ///в целевой
        public Valute? SelectedInCode
        {
            get { return selectedInCode; }
            set
            {
                if (selectedInCode != value)
                {
                    selectedInCode = value;
                    OnPropertyChanged();
                    //пересчитываем значение при изменении валюты
                    UpdateValue2FromValue1();
                }
            }
        }
        ///выбранная целевая валюта (в которую конвертируем)
        ///в целевой
        public Valute? SelectedOutCode
        {
            get { return selectedOutCode; }
            set
            {
                if (selectedOutCode != value)
                {
                    selectedOutCode = value;
                    OnPropertyChanged();
                    //пересчитываем значение при изменении валюты
                    UpdateValue2FromValue1();
                }
            }
        }
        ///пересчитывает значение во второй валюте на основе значения в первой валюте
        ///формула Value2 = Value1 * (RateIn / RateOut)
        private void UpdateValue2FromValue1()
        {
            //предотвращает циклические обновления
            if (_isUpdating) return;

            _isUpdating = true;

            if (string.IsNullOrWhiteSpace(v1))
            {
                //если первое значение пустое, очищаем второе
                Value2 = string.Empty;
            }
            else if (decimal.TryParse(v1.Replace(",", "."), System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out decimal val1) 
                && SelectedInCode != null && SelectedOutCode != null)
            {
                try
                {
                    //выполняем конвертацию(умножаем на курс исходной валюты и делим на курс целевой )
                    decimal result = val1 * SelectedInCode.Rate / SelectedOutCode.Rate;
                    //округляем до 4 знаков после запятой
                    decimal val2 = Math.Round(result, 4);
                    Value2 = val2.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
                catch 
                {
                    //в случае ошибки оставляем значение без изменений
                }
            }
            _isUpdating = false;
        }
        ///пересчитывает значение в первой валюте на основе значения во 2 валюте
        ///формула: Value1 = Value2 * (RateOut / RateIn)
        private void UpdateValue1FromValue2()
        {
            //предотвращает циклические обновления
            if (_isUpdating) return;

            _isUpdating = true;

            if (string.IsNullOrWhiteSpace(v2))
            {
                //если 2 значение пустое, очищает 1
                Value1 = string.Empty;
            }
            else if (decimal.TryParse(v2.Replace(",", "."), System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out decimal val2) 
                && SelectedInCode != null && SelectedOutCode != null)
            {
                try
                {
                    //выполняет обратную конвертацию( умножаем на курс целевой валюты и делим на курс исходной)
                    //или так val2 * (SelectedOutCode.Rate / SelectedInCode.Rate)
                    decimal result = val2 * SelectedOutCode.Rate / SelectedInCode.Rate;
                    //округляем до 4 знаков после запятой
                    decimal val1 = Math.Round(result, 4);
                    Value1 = val1.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
                catch 
                {
                    //в случае ошибки оставляем значение без изменений
                }
            }
            _isUpdating = false;
        }
        ///загружает курсы валют для выбранной даты
        ///восстанавливает выбранные валюты из сохраненных настроек
        private async Task LoadCurrencies()
        {
            //получаем курсы валют через сервис
            var result = await CurrencyService.GetCurrencyRatesAsync(Date);

            if (result.Currencies != null && result.Currencies.Count > 0)
            {
                Currencies = result.Currencies;
                //сохраняет фактическую дату на которую найдены курсы
                actualDate = result.ActualDate;

                //восстанавливаем выбранные валюты только при 1 загрузке
                if (SelectedOutCode == null && SelectedInCode == null)
                {
                    var outCode = Preferences.Get("SelectedOutCode", "");
                    var inCode = Preferences.Get("SelectedInCode", "");

                    if (!string.IsNullOrEmpty(outCode) && !string.IsNullOrEmpty(inCode))
                    {
                        //ищем валюты по сохраненным кодам
                        SelectedOutCode = Currencies.FirstOrDefault(c => c.CharCode == outCode);
                        SelectedInCode = Currencies.FirstOrDefault(c => c.CharCode == inCode);
                    }
                    else
                    {
                        //если нет сохраненных валют - устанавливаем значения по умолчанию
                        SelectedInCode = Currencies.FirstOrDefault(c => c.CharCode == "RUB");
                        SelectedOutCode = Currencies.FirstOrDefault(c => c.CharCode == "USD");
                    }
                }
                
                //обновляем текст с информацией о дате
                OnPropertyChanged(nameof(DateText));
            }
        }
        ///сохраняет текущее состояние приложения в преференсе
        ///схраняются: дата, значения в полях ввода, выбранные валюты
        public void SaveState()
        {
            Preferences.Set("Date", Date);
            Preferences.Set("Value1", Value1 ?? "");
            Preferences.Set("Value2", Value2 ?? "");
            Preferences.Set("SelectedInCode", (SelectedInCode == null ? "" : SelectedInCode.CharCode));
            Preferences.Set("SelectedOutCode", (SelectedOutCode == null ? "" : SelectedOutCode.CharCode));
        }
        ///событие изменения свойства (для реализации INotifyPropertyChanged)
        public event PropertyChangedEventHandler? PropertyChanged;
        ///вызывает событие изменения свойства и сохраняет состояние
        public void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            //сохраняеи состояние только после завершения начальной загрузки
            if (!_isLoading)
            {
                SaveState();
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}