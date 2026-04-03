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
    /// Логика взаимодействия для RequestDetailsPage.xaml
    /// </summary>
    public partial class RequestDetailsPage : Page
    {
        private int requestId;
        private Users currentUser;
        private string roleName;
        private Requests currentRequest;

        public RequestDetailsPage(int id, Users user, string role)
        {
            InitializeComponent();
            requestId = id;
            currentUser = user;
            roleName = role;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            currentRequest = Connection.db.Requests.FirstOrDefault(r => r.id_request == requestId);

            if (currentRequest == null)
            {
                MessageBox.Show("Заявка не найдена!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var equipment = Connection.db.Equipment.FirstOrDefault(eq => eq.id_equipment == currentRequest.id_equipment);
            var client = Connection.db.Clients.FirstOrDefault(c => c.id_client == currentRequest.id_client);

            txtNumber.Text = currentRequest.request_number;
            txtDate.Text = currentRequest.creation_date.ToString("dd.MM.yyyy");
            txtEquipment.Text = equipment?.equipment_name ?? "Неизвестно";
            txtClient.Text = client?.client_name ?? "Неизвестно";
            txtDescription.Text = currentRequest.description;

            var statuses = Connection.db.Statuses.ToList();
            cmbStatus.ItemsSource = statuses;
            cmbStatus.DisplayMemberPath = "status_name";
            cmbStatus.SelectedValuePath = "id_status";
            cmbStatus.SelectedValue = currentRequest.id_status;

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
            cmbExecutor.SelectedValue = currentRequest.assigned_to ?? 0;

            if (currentRequest.deadline_date.HasValue)
            {
                dpDeadline.SelectedDate = currentRequest.deadline_date.Value;
            }

            if (roleName == "Менеджер" || roleName == "Администратор")
            {
                borderManagerActions.Visibility = Visibility.Visible;
                var specialists = Connection.db.Users.Where(u => u.id_role == 3).ToList();
                cmbSpecialist.ItemsSource = specialists;
                cmbSpecialist.DisplayMemberPath = "full_name";
                cmbSpecialist.SelectedValuePath = "id_user";
            }

            LoadComments();
        }

        private void LoadComments()
        {
            var allComments = Connection.db.Comments.Where(c => c.id_request == requestId).OrderByDescending(c => c.comment_date).ToList();
            var result = new List<dynamic>();

            foreach (var c in allComments)
            {
                var user = Connection.db.Users.FirstOrDefault(u => u.id_user == c.id_user);
                string userName = user?.full_name ?? "Неизвестно";

                result.Add(new
                {
                    c.comment_text,
                    comment_date = c.comment_date.HasValue ? c.comment_date.Value.ToString("dd.MM.yyyy HH:mm") : "",
                    user_name = userName
                });
            }

            lvComments.ItemsSource = result;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                currentRequest.id_status = (int)cmbStatus.SelectedValue;

                int executorId = (int)cmbExecutor.SelectedValue;
                currentRequest.assigned_to = executorId == 0 ? (int?)null : executorId;

                currentRequest.deadline_date = dpDeadline.SelectedDate;
                currentRequest.description = txtDescription.Text;
                Connection.db.SaveChanges();

                MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddSpecialist_Click(object sender, RoutedEventArgs e)
        {
            if (cmbSpecialist.SelectedItem == null)
            {
                MessageBox.Show("Выберите специалиста для привлечения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var selectedSpecialist = (Users)cmbSpecialist.SelectedItem;
                var action = new Repair_actions();
                action.id_request = requestId;
                action.id_manager = currentUser.id_user;
                action.additional_specialist_id = selectedSpecialist.id_user;
                action.action_reason = $"Привлечён по запросу исполнителя {DateTime.Now:dd.MM.yyyy HH:mm}";
                action.action_date = DateTime.Now;

                Connection.db.Repair_actions.Add(action);
                Connection.db.SaveChanges();

                MessageBox.Show($"Специалист {selectedSpecialist.full_name} успешно привлечён к работе!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExtendDeadline_Click(object sender, RoutedEventArgs e)
        {
            if (dpNewDeadline.SelectedDate == null)
            {
                MessageBox.Show("Выберите новую дату выполнения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (chkClientAgreement.IsChecked != true)
            {
                MessageBox.Show("Необходимо согласие клиента на продление срока!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                currentRequest.deadline_date = dpNewDeadline.SelectedDate;
                currentRequest.extension_reason = $"Срок продлён до {dpNewDeadline.SelectedDate.Value:dd.MM.yyyy}";
                currentRequest.client_agreement = true;

                var status = Connection.db.Statuses.FirstOrDefault(s => s.status_name == "Продлен срок");
                if (status != null)
                {
                    currentRequest.id_status = status.id_status;
                }

                Connection.db.SaveChanges();
                dpDeadline.SelectedDate = dpNewDeadline.SelectedDate;
                MessageBox.Show("Срок выполнения заявки успешно продлён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddComment_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewComment.Text))
            {
                MessageBox.Show("Введите текст комментария!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var comment = new Comments();
                comment.id_request = requestId;
                comment.id_user = currentUser.id_user;
                comment.comment_text = txtNewComment.Text;
                comment.comment_date = DateTime.Now;

                Connection.db.Comments.Add(comment);
                Connection.db.SaveChanges();

                txtNewComment.Text = "";
                LoadComments();
                MessageBox.Show("Комментарий успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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