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
    /// Логика взаимодействия для AddEditRequestPage.xaml
    /// </summary>
    public partial class AddEditRequestPage : Page
    {
        private int? editRequestId;
        private Users currentUser;
        private string roleName;

        public AddEditRequestPage(int? requestId, Users user, string role)
        {
            InitializeComponent();
            editRequestId = requestId;
            currentUser = user;
            roleName = role;

            if (editRequestId.HasValue)
            {
                titleBlock.Text = "РЕДАКТИРОВАНИЕ ЗАЯВКИ";
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var equipment = Connection.db.Equipment.ToList();
            cmbEquipment.ItemsSource = equipment;

            var clients = Connection.db.Clients.ToList();
            cmbClient.ItemsSource = clients;

            var failureTypes = Connection.db.Failure_types.ToList();
            cmbFailureType.ItemsSource = failureTypes;

            var executors = Connection.db.Users.Where(u => u.id_role == 3).ToList();
            var executorList = new List<dynamic>();
            executorList.Add(new { id_user = 0, full_name = "Не назначен" });
            foreach (var ex in executors)
            {
                executorList.Add(new { ex.id_user, ex.full_name });
            }
            cmbExecutor.ItemsSource = executorList;
            cmbExecutor.DisplayMemberPath = "full_name";
            cmbExecutor.SelectedValuePath = "id_user";

            if (editRequestId.HasValue)
            {
                var request = Connection.db.Requests.FirstOrDefault(r => r.id_request == editRequestId.Value);
                if (request != null)
                {
                    txtNumber.Text = request.request_number;
                    cmbEquipment.SelectedValue = request.id_equipment;
                    cmbClient.SelectedValue = request.id_client;
                    cmbFailureType.SelectedValue = request.id_failure_type;
                    cmbExecutor.SelectedValue = request.assigned_to ?? 0;
                    dpDeadline.SelectedDate = request.deadline_date;
                    txtDescription.Text = request.description;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Введите номер заявки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbEquipment.SelectedItem == null)
            {
                MessageBox.Show("Выберите оборудование!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbClient.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbFailureType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип неисправности!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (editRequestId.HasValue)
                {
                    var request = Connection.db.Requests.FirstOrDefault(r => r.id_request == editRequestId.Value);
                    if (request != null)
                    {
                        request.request_number = txtNumber.Text;
                        request.id_equipment = (int)cmbEquipment.SelectedValue;
                        request.id_client = (int)cmbClient.SelectedValue;
                        request.id_failure_type = (int)cmbFailureType.SelectedValue;

                        int executorId = (int)cmbExecutor.SelectedValue;
                        request.assigned_to = executorId == 0 ? (int?)null : executorId;

                        request.deadline_date = dpDeadline.SelectedDate;
                        request.description = txtDescription.Text;

                        Connection.db.SaveChanges();
                        MessageBox.Show("Заявка успешно изменена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    int maxId = 0;
                    var allRequests = Connection.db.Requests.ToList();
                    foreach (var r in allRequests)
                    {
                        if (r.id_request > maxId) maxId = r.id_request;
                    }

                    var newRequest = new Requests();
                    newRequest.id_request = maxId + 1;
                    newRequest.request_number = txtNumber.Text;
                    newRequest.creation_date = DateTime.Now;
                    newRequest.id_equipment = (int)cmbEquipment.SelectedValue;
                    newRequest.id_client = (int)cmbClient.SelectedValue;
                    newRequest.id_failure_type = (int)cmbFailureType.SelectedValue;

                    int executorId = (int)cmbExecutor.SelectedValue;
                    newRequest.assigned_to = executorId == 0 ? (int?)null : executorId;

                    newRequest.deadline_date = dpDeadline.SelectedDate;
                    newRequest.description = txtDescription.Text;

                    var status = Connection.db.Statuses.FirstOrDefault(s => s.status_name == "В ожидании");
                    if (status != null)
                    {
                        newRequest.id_status = status.id_status;
                    }

                    newRequest.client_agreement = false;
                    newRequest.qr_code_generated = false;
                    Connection.db.Requests.Add(newRequest);
                    Connection.db.SaveChanges();
                    MessageBox.Show("Заявка успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}