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
    /// Логика взаимодействия для StatisticsPage.xaml
    /// </summary>
    public partial class StatisticsPage : Page
    {
        private Users currentUser;
        private string roleName;

        public StatisticsPage(Users user, string role)
        {
            InitializeComponent();
            currentUser = user;
            roleName = role;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var allRequests = Connection.db.Requests.ToList();
            int total = allRequests.Count;
            txtTotalRequests.Text = total.ToString();

            var completedStatus = Connection.db.Statuses.FirstOrDefault(s => s.status_name == "Выполнено");
            int completed = 0;
            if (completedStatus != null)
            {
                completed = allRequests.Count(r => r.id_status == completedStatus.id_status);
            }
            txtCompletedRequests.Text = completed.ToString();

            int percentComplete = total > 0 ? (completed * 100 / total) : 0;

            var completedRequests = allRequests.Where(r => r.id_status == completedStatus?.id_status).ToList();
            double avgDays = 0;
            if (completedRequests.Any())
            {
                var timeSpans = new List<double>();
                foreach (var r in completedRequests)
                {
                    if (r.deadline_date.HasValue)
                    {
                        var days = (r.deadline_date.Value - r.creation_date).TotalDays;
                        if (days > 0) timeSpans.Add(days);
                    }
                }
                if (timeSpans.Any())
                {
                    avgDays = Math.Round(timeSpans.Average(), 1);
                }
            }
            txtAvgTime.Text = avgDays > 0 ? $"{avgDays} дн." : "—";

            var failureTypes = Connection.db.Failure_types.ToList();
            var stats = new List<dynamic>();

            foreach (var ft in failureTypes)
            {
                int count = allRequests.Count(r => r.id_failure_type == ft.id_failure_type);
                int completedCount = 0;
                if (completedStatus != null)
                {
                    completedCount = allRequests.Count(r => r.id_failure_type == ft.id_failure_type && r.id_status == completedStatus.id_status);
                }
                string percent = count > 0 ? $"{completedCount * 100 / count}%" : "0%";

                stats.Add(new
                {
                    ft.type_name,
                    count = count,
                    completed = completedCount,
                    percent = percent
                });
            }

            lvFailureStats.ItemsSource = stats;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainMenuPage(currentUser, roleName));
        }
    }
}