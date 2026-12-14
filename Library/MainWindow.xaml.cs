using System;
using System.Windows;

namespace Library
{
    public partial class MainWindow : Window
    {
        public static int CurrentUserId { get; private set; }
        public static string CurrentUserRole { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
           
        }

        public MainWindow(int userId, string fullName, string roleName) : this()
        {
            CurrentUserId = userId;
            CurrentUserRole = roleName;

            if (TxtUserFullName != null)
                TxtUserFullName.Text = fullName;

            if (TxtUserRole != null)
            {
                TxtUserRole.Text = roleName;
                TxtUserRole.Foreground = (roleName == "Администратор")
                    ? System.Windows.Media.Brushes.White
                    : System.Windows.Media.Brushes.White;
            }
        }

        private void BtnLoans_Click(object sender, RoutedEventArgs e)
        {
            BookLoansWindow win = new BookLoansWindow();
            win.Owner = this;
            win.Width = this.ActualWidth;
            win.Height = this.ActualHeight;
            win.Left = this.Left;
            win.Top = this.Top;
            win.WindowState = this.WindowState;
            win.ShowDialog();
        }

        private void BtnBooks_Click(object sender, RoutedEventArgs e)
        {
            BooksWindow win = new BooksWindow();
            win.Owner = this;
            win.Width = this.ActualWidth;
            win.Height = this.ActualHeight;
            win.Left = this.Left;
            win.Top = this.Top;
            win.WindowState = this.WindowState;
            win.ShowDialog();
        }

        private void BtnReaders_Click(object sender, RoutedEventArgs e)
        {
            ReadersWindow win = new ReadersWindow();
            win.Owner = this;
            win.Width = this.ActualWidth;
            win.Height = this.ActualHeight;
            win.Left = this.Left;
            win.Top = this.Top;
            win.WindowState = this.WindowState;
            win.ShowDialog();
        }

        private void BtnDebtors_Click(object sender, RoutedEventArgs e)
        {
            DebtorsReportWindow win = new DebtorsReportWindow();
            win.Owner = this;
            win.Width = this.ActualWidth;
            win.Height = this.ActualHeight;
            win.Left = this.Left;
            win.Top = this.Top;
            win.WindowState = this.WindowState;
            win.ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти из учетной записи?",
                                         "Подтверждение выхода",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}
