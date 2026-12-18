using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChudoObuv
{
    public partial class AuthorizationWindow : Window
    {
        public AuthorizationWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTb.Text.Trim();
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Пожалуйста, введите логин!", "Ошибка ввода",MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var user = ShoeSalesEntities.GetContext().Users
                .FirstOrDefault(u => u.Login == login);

            if (user == null)
            {
                MessageBox.Show("Пользователь с таким логином не найден. Проверьте правильность ввода.","Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MessageBox.Show($"Добро пожаловать, {user.Surname} {user.Name}!","Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            MainMenuWindow mainWindow = new MainMenuWindow(user);
            mainWindow.Show();
            this.Close();
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            MainMenuWindow mainWindow = new MainMenuWindow(null);
            mainWindow.Show();
            this.Close();
        }
    }
}
