using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Converter.Models
{
    public class Valute : INotifyPropertyChanged
    {
        private string _charCode = string.Empty;
        private string _name = string.Empty;
        private int _nominal;
        private decimal _value;

        ///буквенный код валюты (например, USD, EUR)
        public string CharCode
        {
            get => _charCode;
            set
            {
                if (_charCode != value)
                {
                    _charCode = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayName));
                }
            }
        }

        ///полное название валюты
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayName));
                }
            }
        }

        ///номинал валюты (количество единиц валюты)
        public int Nominal
        {
            get => _nominal;
            set
            {
                if (_nominal != value)
                {
                    _nominal = value;
                    OnPropertyChanged();
                }
            }
        }

        ///курс валюты к рублю (стоимость номинала единиц валюты в рублях)
        public decimal Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Rate));
                }
            }
        }

        ///курс одной единицы валюты к рублю(Value / Nominal)
        public decimal Rate => Nominal > 0 ? Value / Nominal : 0;

        ///отображаемое имя валюты для выбора в Picker
        ///формат: "название (КОД)"
        public string DisplayName => $"{Name} ({CharCode})";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
