using CycleWpf.DBCon;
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

namespace CycleWpf.Pages
{
    public partial class AuthPages : Page
    {
        public static List<Users> users { get; set; }
        public AuthPages()
        {
            InitializeComponent();
        }

        private void AuthBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTb.Text.Trim();
            string password = PasswordTb.Password.Trim();
            users = new List<Users>(Connection.cycle.Users.ToList());
            Users currentUser = users.FirstOrDefault(x => x.Login.Trim() == login && x.Pass.Trim() == password);
            if (currentUser != null)
            {
                MessageBox.Show("Авторизация прошла успешно");
                if (currentUser.ID_Role == 1)
                {
                    NavigationService.Navigate(new AdminProductListPages(currentUser));
                }
                else if (currentUser.ID_Role == 2)
                {
                    NavigationService.Navigate(new ManagerProductListPages(currentUser));
                }
                else if (currentUser.ID_Role == 3)
                {
                    NavigationService.Navigate(new ClientProductListPages(currentUser));
                }
                else
                {
                    MessageBox.Show("авторизация прошла неуспешно");
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GuestProductListPages());
        }
    }
}