using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AnimalShelterApp
{
    public partial class AnimalEditWindow : Window
    {
        private AnimalShelterDBEntities1 db = new AnimalShelterDBEntities1();
        private int? animalId = null;
        public string WindowTitle { get; set; }

        // Конструктор для добавления нового животного
        public AnimalEditWindow()
        {
            InitializeComponent();
            WindowTitle = "🐾 Добавление нового животного";
            DataContext = this;
            LoadSpeciesAndBreeds();
            dpArrivalDate.SelectedDate = DateTime.Now;
        }

        // Конструктор для редактирования существующего
        public AnimalEditWindow(int id) : this()
        {
            animalId = id;
            WindowTitle = "✏ Редактирование животного";
            DataContext = this;
            LoadAnimalData();
        }

        private void LoadSpeciesAndBreeds()
        {
            cmbSpecies.ItemsSource = db.Species.ToList();
            cmbSpecies.SelectionChanged += CmbSpecies_SelectionChanged;
        }

        private void CmbSpecies_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbSpecies.SelectedItem != null)
            {
                int speciesId = (int)cmbSpecies.SelectedValue;
                cmbBreed.ItemsSource = db.Breeds.Where(b => b.SpeciesID == speciesId).ToList();
                cmbBreed.SelectedIndex = -1;
            }
        }

        private void LoadAnimalData()
        {
            var animal = db.Animals.Find(animalId);
            if (animal == null) return;

            txtName.Text = animal.Name;
            cmbSpecies.SelectedValue = animal.SpeciesID;

            if (animal.SpeciesID > 0)
            {
                cmbBreed.ItemsSource = db.Breeds.Where(b => b.SpeciesID == animal.SpeciesID).ToList();
            }
            cmbBreed.SelectedValue = animal.BreedID;

            if (animal.Gender == "Мужской")
                cmbGender.SelectedIndex = 0;
            else if (animal.Gender == "Женский")
                cmbGender.SelectedIndex = 1;

            dpBirthDate.SelectedDate = animal.BirthDate;
            dpArrivalDate.SelectedDate = animal.ArrivalDate;

            if (animal.Status == "В приюте")
                cmbStatus.SelectedIndex = 0;
            else if (animal.Status == "Пристроен")
                cmbStatus.SelectedIndex = 1;
            else if (animal.Status == "На передержке")
                cmbStatus.SelectedIndex = 2;

            txtDescription.Text = animal.Description;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите кличку животного", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbSpecies.SelectedItem == null)
            {
                MessageBox.Show("Выберите вид животного", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbGender.SelectedItem == null)
            {
                MessageBox.Show("Выберите пол животного", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpArrivalDate.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату поступления", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Animals animal;

                if (animalId == null)
                {
                    animal = new Animals();
                    db.Animals.Add(animal);
                }
                else
                {
                    animal = db.Animals.Find(animalId);
                    if (animal == null)
                    {
                        MessageBox.Show("Животное не найдено", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                animal.Name = txtName.Text;
                animal.SpeciesID = (int)cmbSpecies.SelectedValue;

                if (cmbBreed.SelectedValue != null)
                    animal.BreedID = (int)cmbBreed.SelectedValue;
                else
                    animal.BreedID = null;

                animal.Gender = ((ComboBoxItem)cmbGender.SelectedItem).Content.ToString();
                animal.BirthDate = dpBirthDate.SelectedDate;
                animal.ArrivalDate = dpArrivalDate.SelectedDate.Value;
                animal.Status = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString();
                animal.Description = txtDescription.Text;

                db.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}