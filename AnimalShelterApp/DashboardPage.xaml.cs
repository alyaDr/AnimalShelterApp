using System;
using System.Linq;
using System.Windows.Controls;

namespace AnimalShelterApp
{
    public partial class DashboardPage : Page
    {
        private AnimalShelterDBEntities1 db = new AnimalShelterDBEntities1();

        public DashboardPage()
        {
            InitializeComponent();
            LoadData();
            SetWelcomeMessage();
        }

        private void SetWelcomeMessage()
        {
            string userName = "";

            if (AppSession.CurrentUser != null)
            {
                string roleName = AppSession.CurrentUser.Roles?.RoleName ?? "";

                if (roleName == "Администратор")
                {
                    userName = $"Администратор {AppSession.CurrentUser.FullName}";
                }
                else if (roleName == "Сотрудник")
                {
                    userName = "Сотрудник";
                }
                else if (roleName == "Волонтёр")
                {
                    userName = "Волонтёр";
                }
                else
                {
                    userName = AppSession.CurrentUser.FullName ?? "Пользователь";
                }
            }

            WelcomeText.Text = $"Добрый день, {userName}! 👋\nРады видеть вас в системе приюта.";
        }

        private void LoadData()
        {
            // Общее количество животных
            int totalAnimals = db.Animals.Count();
            TotalAnimals.Text = totalAnimals.ToString();

            // Количество пристроенных животных
            int adoptedAnimals = db.Animals.Count(a => a.Status == "Пристроен");
            AdoptedAnimals.Text = adoptedAnimals.ToString();

            // Количество активных заявок (не завершённых)
            int activeApplications = db.Applications.Count(a => a.Status != "Животное передано" && a.Status != "Отказ");
            ActiveApplications.Text = activeApplications.ToString();

            // Количество волонтёров
            int totalVolunteers = db.Volunteers.Count();
            TotalVolunteers.Text = totalVolunteers.ToString();

            // Последние 5 поступивших животных
            var recentAnimals = db.Animals.Include("Species")
                                          .OrderByDescending(a => a.ArrivalDate)
                                          .Take(5)
                                          .ToList();
            RecentAnimalsGrid.ItemsSource = recentAnimals;
        }
    }
}
