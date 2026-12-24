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
    public partial class AccountantWindow : Window
    {
        public AccountantWindow()
        {
            InitializeComponent();
            EmpGrid.ItemsSource = Data.Employees;
            EmpGrid.SelectedIndex = 0;
            AccGrid.ItemsSource = Data.Accruals;
            UpdateTotal();
        }

        private void Emp_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (EmpGrid.SelectedItem is Employee emp)
                RateText.Text = $"Ставка: {emp.HourRate} руб./час";
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!(EmpGrid.SelectedItem is Employee emp)) return;
            if (!decimal.TryParse(HoursBox.Text, out decimal hours) || hours <= 0 || hours > 744)
            {
                MessageBox.Show("Введите часы числом от 1 до 744");
                return;
            }
            Data.Accruals.Add(new Accrual { Date = DateTime.Today, FullName = emp.FullName, Hours = hours, Rate = emp.HourRate });
            HoursBox.Clear();
            UpdateTotal();
        }

        private IEnumerable<Accrual> MonthAccruals() =>
            Data.Accruals.Where(a => a.Date.Month == DateTime.Today.Month && a.Date.Year == DateTime.Today.Year);

        private void UpdateTotal() => TotalText.Text = $"Итого за месяц: {MonthAccruals().Sum(a => a.Sum):N2} руб.";

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog { Filter = "Текстовый файл|*.txt", FileName = "salary.txt" };
            if (dialog.ShowDialog() != true) return;
            var lines = MonthAccruals()
                .Select(a => $"{a.Date:dd.MM.yyyy}; {a.FullName}; {a.Hours} ч x {a.Rate} = {a.Sum:N2}").ToList();
            lines.Add(TotalText.Text);
            File.WriteAllLines(dialog.FileName, lines, Encoding.UTF8);
            MessageBox.Show("Файл сохранён");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
