using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AnimalShelterApp
{
    public partial class VolunteersPage : Page
    {
        private AnimalShelterDBEntities1 db = new AnimalShelterDBEntities1();
        private Volunteers currentVolunteer;
        private Tasks currentTask;
        private Tasks currentEditTask;

        public VolunteersPage()
        {
            InitializeComponent();
            LoadVolunteers();
        }

        private void LoadVolunteers()
        {
            var list = db.Volunteers.ToList();
            VolunteersGrid.ItemsSource = list;
            ApplyFilter();
            UpdateCount();
        }

        private void LoadTasks()
        {
            if (currentVolunteer != null)
            {
                var tasks = db.Tasks.Where(t => t.VolunteerID == currentVolunteer.VolunteerID).ToList();
                TasksGrid.ItemsSource = tasks;
            }
            else
            {
                TasksGrid.ItemsSource = null;
            }
        }

        private void ApplyFilter()
        {
            string search = SearchBox.Text?.ToLower() ?? "";
            var all = db.Volunteers.ToList();
            var filtered = all.Where(v => v.FullName.ToLower().Contains(search)).ToList();
            VolunteersGrid.ItemsSource = filtered;
            UpdateCount();
        }

        private void UpdateCount()
        {
            int count = (VolunteersGrid.ItemsSource as System.Collections.IEnumerable)?.Cast<object>().Count() ?? 0;
            RecordsCount.Text = $"Всего волонтёров: {count}";
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void VolunteersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            currentVolunteer = VolunteersGrid.SelectedItem as Volunteers;
            LoadTasks();
        }

        private void TasksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            currentTask = TasksGrid.SelectedItem as Tasks;
        }

        // ========== ВОЛОНТЁРЫ ==========
        private void AddVolunteerBtn_Click(object sender, RoutedEventArgs e)
        {
            currentVolunteer = null;
            ClearVolunteerForm();
            VolunteerFormTitle.Text = "➕ Добавление волонтёра";
            VolunteerForm.Visibility = Visibility.Visible;
            TaskForm.Visibility = Visibility.Collapsed;
            EditTaskForm.Visibility = Visibility.Collapsed;
        }

        private void EditVolunteerBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentVolunteer == null)
            {
                MessageBox.Show("Выберите волонтёра");
                return;
            }
            LoadVolunteerToForm(currentVolunteer);
            VolunteerFormTitle.Text = "✏ Редактирование волонтёра";
            VolunteerForm.Visibility = Visibility.Visible;
            TaskForm.Visibility = Visibility.Collapsed;
            EditTaskForm.Visibility = Visibility.Collapsed;
        }

        private void DeleteVolunteerBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentVolunteer == null)
            {
                MessageBox.Show("Выберите волонтёра");
                return;
            }
            if (MessageBox.Show($"Удалить {currentVolunteer.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    var tasks = db.Tasks.Where(t => t.VolunteerID == currentVolunteer.VolunteerID).ToList();
                    db.Tasks.RemoveRange(tasks);
                    db.Volunteers.Remove(currentVolunteer);
                    db.SaveChanges();
                    LoadVolunteers();
                    LoadTasks();
                    MessageBox.Show("Волонтёр удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearVolunteerForm()
        {
            txtFullName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            dpJoinDate.SelectedDate = DateTime.Now;
        }

        private void LoadVolunteerToForm(Volunteers v)
        {
            txtFullName.Text = v.FullName;
            txtPhone.Text = v.Phone;
            txtEmail.Text = v.Email;
            dpJoinDate.SelectedDate = v.JoinDate;
        }

        private void SaveVolunteer_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон");
                return;
            }

            Volunteers volunteer = currentVolunteer == null ? new Volunteers() : db.Volunteers.Find(currentVolunteer.VolunteerID);
            if (currentVolunteer == null) db.Volunteers.Add(volunteer);
            volunteer.FullName = txtFullName.Text;
            volunteer.Phone = txtPhone.Text;
            volunteer.Email = txtEmail.Text;
            volunteer.JoinDate = dpJoinDate.SelectedDate ?? DateTime.Now;
            db.SaveChanges();
            LoadVolunteers();
            VolunteerForm.Visibility = Visibility.Collapsed;
            MessageBox.Show("Сохранено!");
        }

        private void CancelVolunteer_Click(object sender, RoutedEventArgs e)
        {
            VolunteerForm.Visibility = Visibility.Collapsed;
        }

        // ========== ЗАДАЧИ ==========
        private void AddTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentVolunteer == null)
            {
                MessageBox.Show("Сначала выберите волонтёра");
                return;
            }
            ClearTaskForm();
            TaskForm.Visibility = Visibility.Visible;
            VolunteerForm.Visibility = Visibility.Collapsed;
            EditTaskForm.Visibility = Visibility.Collapsed;
        }

        private void ClearTaskForm()
        {
            txtTaskDesc.Text = "";
            dpDueDate.SelectedDate = DateTime.Now.AddDays(7);
        }

        private void SaveTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskDesc.Text))
            {
                MessageBox.Show("Введите описание задачи");
                return;
            }

            var task = new Tasks
            {
                VolunteerID = currentVolunteer.VolunteerID,
                Description = txtTaskDesc.Text,
                DueDate = dpDueDate.SelectedDate ?? DateTime.Now.AddDays(7),
                IsCompleted = false
            };
            db.Tasks.Add(task);
            db.SaveChanges();
            LoadTasks();
            TaskForm.Visibility = Visibility.Collapsed;
            MessageBox.Show("Задача добавлена!");
        }

        private void CancelTask_Click(object sender, RoutedEventArgs e)
        {
            TaskForm.Visibility = Visibility.Collapsed;
        }

        private void CompleteTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentTask == null)
            {
                MessageBox.Show("Выберите задачу");
                return;
            }
            currentTask.IsCompleted = true;
            db.SaveChanges();
            LoadTasks();
            MessageBox.Show("Задача отмечена как выполненная!");
        }

        // ========== РЕДАКТИРОВАНИЕ ЗАДАЧИ ==========
        private void EditTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentTask == null)
            {
                MessageBox.Show("Выберите задачу", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            currentEditTask = currentTask;
            txtEditTaskDesc.Text = currentTask.Description;
            dpEditDueDate.SelectedDate = currentTask.DueDate;
            EditTaskForm.Visibility = Visibility.Visible;
            TaskForm.Visibility = Visibility.Collapsed;
            VolunteerForm.Visibility = Visibility.Collapsed;
        }

        private void SaveEditedTask_Click(object sender, RoutedEventArgs e)
        {
            if (currentEditTask == null) return;

            if (string.IsNullOrWhiteSpace(txtEditTaskDesc.Text))
            {
                MessageBox.Show("Введите описание задачи", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            currentEditTask.Description = txtEditTaskDesc.Text;
            currentEditTask.DueDate = dpEditDueDate.SelectedDate ?? DateTime.Now.AddDays(7);
            db.SaveChanges();
            LoadTasks();
            EditTaskForm.Visibility = Visibility.Collapsed;
            MessageBox.Show("Задача обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CancelEditTask_Click(object sender, RoutedEventArgs e)
        {
            EditTaskForm.Visibility = Visibility.Collapsed;
        }

        // ========== УДАЛЕНИЕ ЗАДАЧИ ==========
        private void DeleteTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentTask == null)
            {
                MessageBox.Show("Выберите задачу", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить задачу?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var taskToDelete = db.Tasks.Find(currentTask.TaskID);
                    if (taskToDelete == null)
                    {
                        MessageBox.Show("Задача не найдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        LoadTasks();
                        return;
                    }

                    db.Tasks.Remove(taskToDelete);
                    db.SaveChanges();
                    LoadTasks();
                    MessageBox.Show("Задача удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}