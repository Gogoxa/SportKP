using SportKP.Models;
using SportKP.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SportKP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;
        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            UserNameText.Text = user.display_name;
            UserRoleText.Text = RoleDisplay(user.role);

            ApplyRolePermissions(user.role);
            MainContent.Content = new DashboardView();
        }

        private static string RoleDisplay(string role) => role switch
        {
            "admin" => "Администратор",
            "organizer" => "Организатор",
            "coach" => "Тренер",
            "athlete" => "Спортсмен",
            _ => role
        };

        private void ApplyRolePermissions(string role)
        {
            switch(role)
            {
                case "admin":
                    break;
                case "organizer":
                    MenuTrainings.Visibility = Visibility.Collapsed;
                    MenuCoaches.Visibility = Visibility.Collapsed;
                    MenuOrganizers.Visibility = Visibility.Collapsed;
                    MenuLogs.Visibility = Visibility.Collapsed;
                    break;
                case "coach":
                    MenuFacilities.Visibility = Visibility.Collapsed;
                    MenuCompetitions.Visibility = Visibility.Collapsed;
                    MenuCoaches.Visibility = Visibility.Collapsed;
                    MenuOrganizers.Visibility = Visibility.Collapsed;
                    MenuLogs.Visibility = Visibility.Collapsed;
                    MenuReports.Visibility = Visibility.Collapsed;
                    break;
                case "athlete":
                    MenuSports.Visibility = Visibility.Collapsed;
                    MenuAthletes.Visibility = Visibility.Collapsed;
                    MenuFacilities.Visibility = Visibility.Collapsed;
                    MenuReports.Visibility = Visibility.Collapsed;
                    MenuCoaches.Visibility = Visibility.Collapsed;
                    MenuOrganizers.Visibility = Visibility.Collapsed;
                    MenuLogs.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void OpenAthletes_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new AthletesView(_currentUser);

        private void OpenClubs_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new ClubsView(_currentUser);

        private void OpenSports_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new SportsView(_currentUser);

        private void OpenFacilities_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new FacilitiesView(_currentUser);

        private void OpenInventory_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new InventoryView(_currentUser);

        private void OpenTrainings_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new TrainingsView(_currentUser);

        private void OpenCompetitions_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new CompetitionsView(_currentUser);

        private void OpenApplications_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new ApplicationsView(_currentUser);

        private void OpenAwards_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new AwardsView(_currentUser);

        private void OpenCoaches_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new CoachesView(_currentUser);

        private void OpenOrganizers_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new OrganizersView(_currentUser);

        private void OpenReports_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new ReportsView(_currentUser);

        private void OpenLogs_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new LogView();

        private void OpenDashboard_Click(object sender, RoutedEventArgs e)
            => MainContent.Content = new DashboardView();

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            DbConfig.ResetToBase();
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}