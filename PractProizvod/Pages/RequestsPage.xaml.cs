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
    /// Логика взаимодействия для RequestsPage.xaml
    /// </summary>
    public partial class RequestsPage : Page
    {
        private Users currentUser;
        private string roleName;
        private object selectedRequest;

        public RequestsPage(Users user, string role)
        {
            InitializeComponent();
            currentUser = user;
            roleName = role;

            if (roleName == "Менеджер" || roleName == "Администратор")
            {
                btnAdd.Visibility = Visibility.Visible;
            }

            var statuses = Connection.db.Statuses.ToList();
            var statusesWithAll = new List<object>();
            statusesWithAll.Add(new { id_status = 0, status_name = "Все статусы" });
            foreach (var s in statuses)
            {
                statusesWithAll.Add(new { s.id_status, s.status_name });
            }
            cmbStatusFilter.ItemsSource = statusesWithAll;
            cmbStatusFilter.DisplayMemberPath = "status_name";
            cmbStatusFilter.SelectedValuePath = "id_status";
            cmbStatusFilter.SelectedIndex = 0;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        private void LoadRequests()
        {
            var allRequests = Connection.db.Requests.ToList();
            var result = new List<object>();

            foreach (var r in allRequests)
            {
                var equipment = Connection.db.Equipment.FirstOrDefault(eq => eq.id_equipment == r.id_equipment);
                var client = Connection.db.Clients.FirstOrDefault(cl => cl.id_client == r.id_client);
                var status = Connection.db.Statuses.FirstOrDefault(st => st.id_status == r.id_status);
                var executor = Connection.db.Users.FirstOrDefault(u => u.id_user == r.assigned_to);

                string equipmentName = equipment?.equipment_name ?? "Неизвестно";
                string clientName = client?.client_name ?? "Неизвестно";
                string statusName = status?.status_name ?? "Неизвестно";
                string executorName = executor != null ? executor.full_name : "Не назначен";
                int statusId = r.id_status;

                if (cmbStatusFilter.SelectedItem != null)
                {
                    int filterId = (int)cmbStatusFilter.SelectedValue;
                    if (filterId != 0 && filterId != statusId)
                    {
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    string search = txtSearch.Text.ToLower();
                    if (!r.request_number.ToLower().Contains(search) &&
                        !clientName.ToLower().Contains(search) &&
                        !equipmentName.ToLower().Contains(search))
                    {
                        continue;
                    }
                }

                var item = new
                {
                    r.id_request,
                    r.request_number,
                    creation_date = r.creation_date.ToString("dd.MM.yyyy"),
                    equipment_name = equipmentName,
                    client_name = clientName,
                    status_name = statusName,
                    executor_name = executorName,
                    deadline_date = r.deadline_date.HasValue ? r.deadline_date.Value.ToString("dd.MM.yyyy") : "Не указан"
                };

                result.Add(item);
            }

            lvRequests.ItemsSource = result;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadRequests();
        }

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadRequests();
        }

        private void lvRequests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedRequest = lvRequests.SelectedItem;
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRequest == null)
            {
                MessageBox.Show("Пожалуйста, выберите заявку.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int id = (int)selectedRequest.GetType().GetProperty("id_request").GetValue(selectedRequest, null);
            NavigationService.Navigate(new RequestDetailsPage(id, currentUser, roleName));
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRequest == null)
            {
                MessageBox.Show("Пожалуйста, выберите заявку.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int id = (int)selectedRequest.GetType().GetProperty("id_request").GetValue(selectedRequest, null);
            NavigationService.Navigate(new AddEditRequestPage(id, currentUser, roleName));
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditRequestPage(null, currentUser, roleName));
        }

        private void btnQR_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRequest == null)
            {
                MessageBox.Show("Пожалуйста, выберите заявку.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int id = (int)selectedRequest.GetType().GetProperty("id_request").GetValue(selectedRequest, null);
                string number = (string)selectedRequest.GetType().GetProperty("request_number").GetValue(selectedRequest, null);

                var requestToUpdate = Connection.db.Requests.FirstOrDefault(r => r.id_request == id);
                if (requestToUpdate != null)
                {
                    requestToUpdate.qr_code_generated = true;
                    Connection.db.SaveChanges();
                }

                NavigationService.Navigate(new QRCodePage(id, number));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainMenuPage(currentUser, roleName));
        }
    }
}