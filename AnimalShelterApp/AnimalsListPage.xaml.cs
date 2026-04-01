using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace AnimalShelterApp
{
    public partial class AnimalsListPage : Page
    {
        private AnimalShelterDBEntities1 db = new AnimalShelterDBEntities1();
        private List<Animals> allAnimals;
        private Animals currentAnimal;

        public AnimalsListPage()
        {
            InitializeComponent();
            LoadData();
            LoadSpecies();
            ConfigureButtonsForRole();
            cmbSpecies.SelectionChanged += (s, e) =>
            {
                if (cmbSpecies.SelectedItem != null)
                {
                    int id = (int)cmbSpecies.SelectedValue;
                    cmbBreed.ItemsSource = db.Breeds.Where(b => b.SpeciesID == id).ToList();
                    cmbBreed.SelectedIndex = -1;
                }
            };
        }

        private void ConfigureButtonsForRole()
        {
            if (AppSession.IsVolunteer)
            {
                AddBtn.Visibility = Visibility.Collapsed;
                EditBtn.Visibility = Visibility.Collapsed;
                DeleteBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            allAnimals = db.Animals.Include("Species").Include("Breeds").ToList();
            ApplyFilter();
        }

        private void LoadSpecies()
        {
            cmbSpecies.ItemsSource = db.Species.ToList();
        }

        private void ApplyFilter()
        {
            if (allAnimals == null) return;
            string search = SearchBox.Text?.ToLower() ?? "";
            string status = (FilterStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
            var filtered = allAnimals.AsEnumerable();
            if (!string.IsNullOrEmpty(search)) filtered = filtered.Where(a => a.Name.ToLower().Contains(search));
            if (status != "Все статусы") filtered = filtered.Where(a => a.Status == status);
            AnimalsGrid.ItemsSource = filtered.ToList();
            RecordsCount.Text = $"Всего животных: {filtered.Count()}";
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
        private void FilterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilter();
        private void AnimalsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            currentAnimal = null;
            ClearForm();
            FormTitle.Text = "➕ Добавление животного";
            EditForm.Visibility = Visibility.Visible;
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var selected = AnimalsGrid.SelectedItem as Animals;
            if (selected == null) { MessageBox.Show("Выберите животное"); return; }
            currentAnimal = selected;
            LoadForm(selected);
            FormTitle.Text = "✏ Редактирование животного";
            EditForm.Visibility = Visibility.Visible;
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var selected = AnimalsGrid.SelectedItem as Animals;
            if (selected == null)
            {
                MessageBox.Show("Выберите животное", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить животное {selected.Name}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Проверяем, есть ли связанные заявки
                    var hasApplications = db.Applications.Any(a => a.AnimalID == selected.AnimalID);

                    if (hasApplications)
                    {
                        MessageBox.Show("Нельзя удалить животное, так как на него есть заявки. Сначала удалите заявки.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    db.Animals.Remove(selected);
                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Животное удалено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearForm()
        {
            txtName.Text = "";
            cmbSpecies.SelectedIndex = -1;
            cmbBreed.ItemsSource = null;
            cmbGender.SelectedIndex = -1;
            dpBirthDate.SelectedDate = null;
            dpArrivalDate.SelectedDate = DateTime.Now;
            cmbStatus.SelectedIndex = 0;
            txtDescription.Text = "";
        }

        private void LoadForm(Animals a)
        {
            txtName.Text = a.Name;
            cmbSpecies.SelectedValue = a.SpeciesID;
            if (a.SpeciesID > 0) cmbBreed.ItemsSource = db.Breeds.Where(b => b.SpeciesID == a.SpeciesID).ToList();
            cmbBreed.SelectedValue = a.BreedID;
            cmbGender.SelectedIndex = a.Gender == "Мужской" ? 0 : 1;
            dpBirthDate.SelectedDate = a.BirthDate;
            dpArrivalDate.SelectedDate = a.ArrivalDate;
            cmbStatus.SelectedIndex = a.Status == "В приюте" ? 0 : a.Status == "Пристроен" ? 1 : 2;
            txtDescription.Text = a.Description;
        }

        private void SaveAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите кличку"); return; }
            if (cmbSpecies.SelectedItem == null) { MessageBox.Show("Выберите вид"); return; }
            if (cmbGender.SelectedItem == null) { MessageBox.Show("Выберите пол"); return; }
            if (dpArrivalDate.SelectedDate == null) { MessageBox.Show("Укажите дату поступления"); return; }

            Animals animal = currentAnimal == null ? new Animals() : db.Animals.Find(currentAnimal.AnimalID);
            if (currentAnimal == null) db.Animals.Add(animal);
            animal.Name = txtName.Text;
            animal.SpeciesID = (int)cmbSpecies.SelectedValue;
            animal.BreedID = cmbBreed.SelectedValue as int?;
            animal.Gender = ((ComboBoxItem)cmbGender.SelectedItem).Content.ToString();
            animal.BirthDate = dpBirthDate.SelectedDate;
            animal.ArrivalDate = dpArrivalDate.SelectedDate.Value;
            animal.Status = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString();
            animal.Description = txtDescription.Text;
            db.SaveChanges();
            LoadData();
            EditForm.Visibility = Visibility.Collapsed;
            MessageBox.Show("Сохранено!");
        }

        private void CancelEdit_Click(object sender, RoutedEventArgs e) => EditForm.Visibility = Visibility.Collapsed;
    }
}