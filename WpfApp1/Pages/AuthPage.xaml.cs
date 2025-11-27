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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbLogin.Text) || string.IsNullOrEmpty(pbPassword.Password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка");
                return;
            }

            var user = Entities.GetContext().User.AsNoTracking().FirstOrDefault(u => u.login == tbLogin.Text);
            if(user == null)
            {
                MessageBox.Show("Пользователь с таким логином не найден", "Ошибка");
                return;
            }

            if (user.password != pbPassword.Password)
            {
                MessageBox.Show("Неверный пароль", "Ошибка");
                pbPassword.Password = "";
                return;
            }

            if(user.roleId == 1)
            {
                NavigationService.Navigate(new AdminPage());
            }
            else if (user.roleId == 2)
            {
                NavigationService.Navigate(new ManagerPage());
            }
            else if (user.roleId == 3)
            {
                NavigationService.Navigate(new ClientPage());
            }
            else
            {
                MessageBox.Show("Ошибка идентификации роли пользователя", "Ошибка");
                return;
            }
        }
    }
}
