using System.Windows;
using System.Windows.Controls;

namespace AnimalShelterApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ConfigureMenuByRole();
            MainFrame.Navigate(new DashboardPage());
        }

        private void ConfigureMenuByRole()
        {
            if (AppSession.CurrentUser == null) return;

            // Если пользователь НЕ администратор – скрываем пункт "Волонтёры"
            if (!AppSession.IsAdmin)
            {
                VolunteersMenuItem.Visibility = Visibility.Collapsed;
            }
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DashboardPage());
        }

        private void Animals_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AnimalsListPage());
        }

        private void Applications_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ApplicationsPage());
        }

        private void Volunteers_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new VolunteersPage());
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
