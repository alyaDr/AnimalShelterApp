using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace AnimalShelterApp
{
    public partial class ApplicationsPage : Page
    {
        private AnimalShelterDBEntities1 db = new AnimalShelterDBEntities1();
        private Applications currentApp;
        private Applications currentEditApp;

        public ApplicationsPage()
        {
            InitializeComponent();
            LoadData();
            LoadAnimals();
        }

        private void LoadData()
        {
            var list = db.Applications.Include("Animals").Include("Applicants").OrderByDescending(a => a.ApplicationDate).ToList();
            ApplicationsGrid.ItemsSource = list;
            RecordsCount.Text = $"Всего заявок: {list.Count}";
        }

        private void LoadAnimals()
        {
            var animals = db.Animals.Where(a => a.Status != "Пристроен").ToList();
            cmbAnimal.ItemsSource = animals;
        }

        private void ApplicationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            currentApp = ApplicationsGrid.SelectedItem as Applications;
        }

        // ========== НОВАЯ ЗАЯВКА ==========
        private void AddAppBtn_Click(object sender, RoutedEventArgs e)
        {
            ClearNewForm();
            NewForm.Visibility = Visibility.Visible;
            StatusForm.Visibility = Visibility.Collapsed;
            EditAppForm.Visibility = Visibility.Collapsed;
        }

        private void ClearNewForm()
        {
            cmbAnimal.SelectedIndex = -1;
            txtFullName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtComments.Text = "";
        }

        private void SaveNewApp_Click(object sender, RoutedEventArgs e)
        {
            if (cmbAnimal.SelectedItem == null) { MessageBox.Show("Выберите животное"); return; }
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Введите ФИО"); return; }
            if (string.IsNullOrWhiteSpace(txtPhone.Text)) { MessageBox.Show("Введите телефон"); return; }

            var applicant = new Applicants
            {
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Address = txtAddress.Text
            };
            db.Applicants.Add(applicant);
            db.SaveChanges();

            var newApp = new Applications
            {
                AnimalID = (int)cmbAnimal.SelectedValue,
                ApplicantID = applicant.ApplicantID,
                ApplicationDate = DateTime.Now,
                Status = "Новая",
                Comments = txtComments.Text
            };
            db.Applications.Add(newApp);
            db.SaveChanges();

            MessageBox.Show("Заявка отправлена!");
            LoadData();
            NewForm.Visibility = Visibility.Collapsed;
        }

        private void CancelNewApp_Click(object sender, RoutedEventArgs e)
        {
            NewForm.Visibility = Visibility.Collapsed;
        }

        // ========== ИЗМЕНЕНИЕ СТАТУСА ==========
        private void ChangeStatusBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentApp == null) { MessageBox.Show("Выберите заявку"); return; }

            foreach (ComboBoxItem item in cmbStatus.Items)
            {
                if (item.Content.ToString() == currentApp.Status)
                {
                    cmbStatus.SelectedItem = item;
                    break;
                }
            }
            txtComment.Text = currentApp.Comments;
            StatusForm.Visibility = Visibility.Visible;
            NewForm.Visibility = Visibility.Collapsed;
            EditAppForm.Visibility = Visibility.Collapsed;
        }

        private void SaveStatus_Click(object sender, RoutedEventArgs e)
        {
            if (currentApp == null) return;

            currentApp.Status = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString();
            currentApp.Comments = txtComment.Text;

            if (currentApp.Status == "Животное передано")
            {
                var animal = db.Animals.Find(currentApp.AnimalID);
                if (animal != null) animal.Status = "Пристроен";
            }

            db.SaveChanges();
            MessageBox.Show("Статус обновлён!");
            LoadData();
            StatusForm.Visibility = Visibility.Collapsed;
        }

        private void CancelStatus_Click(object sender, RoutedEventArgs e)
        {
            StatusForm.Visibility = Visibility.Collapsed;
        }

        // ========== РЕДАКТИРОВАНИЕ ЗАЯВКИ ==========
        private void EditAppBtn_Click(object sender, RoutedEventArgs e)
        {
            var selected = ApplicationsGrid.SelectedItem as Applications;
            if (selected == null)
            {
                MessageBox.Show("Выберите заявку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            currentEditApp = selected;

            // Загружаем данные в форму
            cmbEditAnimal.SelectedValue = selected.AnimalID;
            txtEditFullName.Text = selected.Applicants?.FullName ?? "";
            txtEditPhone.Text = selected.Applicants?.Phone ?? "";
            txtEditEmail.Text = selected.Applicants?.Email ?? "";
            txtEditAddress.Text = selected.Applicants?.Address ?? "";
            txtEditComments.Text = selected.Comments ?? "";

            // Загружаем список животных
            var animals = db.Animals.Where(a => a.Status != "Пристроен").ToList();
            cmbEditAnimal.ItemsSource = animals;

            EditAppForm.Visibility = Visibility.Visible;
            NewForm.Visibility = Visibility.Collapsed;
            StatusForm.Visibility = Visibility.Collapsed;
        }

        private void SaveEditedApp_Click(object sender, RoutedEventArgs e)
        {
            if (currentEditApp == null) return;

            if (string.IsNullOrWhiteSpace(txtEditFullName.Text))
            {
                MessageBox.Show("Введите ФИО заявителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEditPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Обновляем данные заявителя
                var applicant = db.Applicants.Find(currentEditApp.ApplicantID);
                if (applicant != null)
                {
                    applicant.FullName = txtEditFullName.Text;
                    applicant.Phone = txtEditPhone.Text;
                    applicant.Email = txtEditEmail.Text;
                    applicant.Address = txtEditAddress.Text;
                }

                // Обновляем данные заявки
                currentEditApp.AnimalID = (int)cmbEditAnimal.SelectedValue;
                currentEditApp.Comments = txtEditComments.Text;

                db.SaveChanges();
                LoadData();
                EditAppForm.Visibility = Visibility.Collapsed;
                MessageBox.Show("Заявка обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelEditApp_Click(object sender, RoutedEventArgs e)
        {
            EditAppForm.Visibility = Visibility.Collapsed;
        }

        // ========== УДАЛЕНИЕ ==========
        private void DeleteAppBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentApp == null) { MessageBox.Show("Выберите заявку"); return; }
            if (MessageBox.Show("Удалить заявку?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.Applications.Remove(currentApp);
                db.SaveChanges();
                LoadData();
            }
        }
    }
}