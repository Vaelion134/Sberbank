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
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            Refresh();
        }

        private void Search_Changed(object sender, TextChangedEventArgs e) => Refresh();

        private void Refresh()
        {
            string q = SearchBox.Text.Trim();
            EmpGrid.ItemsSource = Data.Employees
                .Where(x => x.FullName.Contains(q, StringComparison.CurrentCultureIgnoreCase)).ToList();
            BranchGrid.ItemsSource = Data.Branches
                .Where(x => x.City.Contains(q, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
