using System;
using System.Linq;
using System.Windows;

namespace Library
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            TxtLogin.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                TxtError.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                using (var db = new user63_dbEntities())
                {
                    var user = db.KP_Users
                                 .FirstOrDefault(u => u.login == login && u.passwordHash == password);

                    if (user == null)
                    {
                        TxtError.Text = "Неверный логин или пароль.";
                        return;
                    }

                    string fullName = $"{user.last_name} {user.name}";

                    if (user.id_role == 1 || (user.KP_Roles != null && user.KP_Roles.roleName == "Администратор"))
                    {
                        MainWindow adminMain = new MainWindow(user.id, fullName, "Администратор");
                        adminMain.Show();
                        this.Close();
                    }
                    else if (user.id_role == 2 || (user.KP_Roles != null && user.KP_Roles.roleName == "Библиотекарь"))
                    {
                        MainWindow librarianMain = new MainWindow(user.id, fullName, "Библиотекарь");
                        librarianMain.Show();
                        this.Close();
                    }
                    else
                    {
                        TxtError.Text = "Для вашей учетной записи не назначена роль в системе.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обращении к базе данных:\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
