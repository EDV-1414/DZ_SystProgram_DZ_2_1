using DZ_2_1.Model;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DZ_2_1.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly EvenSumCalculator _calculator;
        private readonly Action<Action> _uiUpdater;
        private CancellationTokenSource? _cancellationTokenSource;

        private string _inputNumber = "10000000";
        private string _result = "Результат: ";
        private int _progress;
        private bool _isCalculating;

        public MainViewModel(Action<Action> uiUpdater)
        {
            _calculator = new EvenSumCalculator();
            _uiUpdater = uiUpdater;

            CalculateCommand = new RelayCommand(_ => StartCalculation(), _ => !IsCalculating);
            CancelCommand = new RelayCommand(_ => CancelCalculation(), _ => IsCalculating);
        }

        public string InputNumber
        {
            get => _inputNumber;
            set
            {
                _inputNumber = value;
                OnPropertyChanged();
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                _result = value;
                OnPropertyChanged();
            }
        }

        public int Progress
        {
            get => _progress;
            set
            {
                _progress = value;
                OnPropertyChanged();
            }
        }

        public bool IsCalculating
        {
            get => _isCalculating;
            set
            {
                _isCalculating = value;
                OnPropertyChanged();
            }
        }

        public ICommand CalculateCommand { get; }
        public ICommand CancelCommand { get; }

        private async void StartCalculation()
        {
            if (!int.TryParse(InputNumber, out int maxNumber) || maxNumber <= 0)
            {
                Result = "Ошибка: введите положительное целое число";
                return;
            }

            _cancellationTokenSource = new CancellationTokenSource();
            IsCalculating = true;
            Result = "Вычисление...";
            Progress = 0;

            try
            {
                var progress = new Progress<int>(value =>
                {
                    Progress = value;
                    Result = $"Вычисление... {value}%";
                });

                long sum = await _calculator.CalculateEvenSumAsync(
                    maxNumber,
                    progress,
                    _cancellationTokenSource.Token);

                if (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    Result = $"Сумма четных чисел от 1 до {maxNumber:N0}: {sum:N0}";
                    Progress = 100;
                }
            }
            catch (OperationCanceledException)
            {
                Result = "Вычисление отменено пользователем";
                Progress = 0;
            }
            catch (Exception ex)
            {
                Result = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsCalculating = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void CancelCalculation()
        {
            _cancellationTokenSource?.Cancel();
            Result = "Отмена вычисления...";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            _uiUpdater(() =>
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            });
        }
    }
}