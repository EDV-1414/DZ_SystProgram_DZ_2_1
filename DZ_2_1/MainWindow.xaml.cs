using DZ_2_1.ViewModel;
using System;
using System.Windows;

namespace DZ_2_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel(ChangeStateView);
        }

        private void ChangeStateView(Action action)
        {
            Dispatcher.BeginInvoke(action);
        }
    }
}