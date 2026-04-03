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
using PractProizvod.DBConnection;

namespace PractProizvod.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainMenuPage.xaml
    /// </summary>
    public partial class MainMenuPage : Page
    {
        private Users currentUser;
        private string roleName;

        public MainMenuPage(Users user, string role)
        {
            InitializeComponent();
            currentUser = user;
            roleName = role;
            txtUserInfo.Text = $"{user.full_name} | {role}";
        }

        private void btnRequests_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RequestsPage(currentUser, roleName));
        }

        private void btnStatistics_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StatisticsPage(currentUser, roleName));
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }
    }
}
