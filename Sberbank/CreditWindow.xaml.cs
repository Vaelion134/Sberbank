using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Sberbank
{
    public partial class CreditWindow : Window
    {
        public CreditWindow()
        {
            InitializeComponent();
            ReqGrid.ItemsSource = Data.Requests;
        }

        private bool IsCar => TypeBox.SelectedIndex == 2;

        private void Type_Changed(object sender, SelectionChangedEventArgs e)
        {
            // событие срабатывает ещё во время загрузки окна, когда панелей нет
            if (SimplePanel == null || CarPanel == null) return;
            SimplePanel.Visibility = IsCar ? Visibility.Collapsed : Visibility.Visible;
            CarPanel.Visibility = IsCar ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string passport = PassportBox.Text.Replace(" ", "");
            TextBox moneyBox = IsCar ? PriceBox : AmountBox;

            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(JobBox.Text)
                || (IsCar && string.IsNullOrWhiteSpace(CarBox.Text)))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            if (passport.Length != 10 || !passport.All(char.IsDigit))
            {
                MessageBox.Show("Паспорт: нужно 10 цифр");
                return;
            }
            if (!int.TryParse(MonthsBox.Text, out int months) || months <= 0
                || !decimal.TryParse(moneyBox.Text, out decimal money) || money <= 0)
            {
                MessageBox.Show("Срок и сумма должны быть положительными числами");
                return;
            }

            Data.Requests.Add(new CreditRequest
            {
                Type = TypeBox.Text, FullName = NameBox.Text.Trim(), Passport = passport,
                Job = JobBox.Text.Trim(), Months = months, Amount = money,
                Car = IsCar ? CarBox.Text.Trim() : "",
                Insurance = IsCar ? InsuranceBox.Text : ""
            });
            foreach (var box in new[] { NameBox, PassportBox, JobBox, MonthsBox, AmountBox, CarBox, PriceBox })
                box.Clear();
            MessageBox.Show("Заявка добавлена");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
