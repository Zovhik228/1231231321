using System.Text;
using System.Windows;
using System.Windows.Controls;
using Obyvv2123.Model;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Obyvv2123.Classes;

namespace Obyvv2123
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow mainWindow;
        Users user;
        public MainWindow()
        {
            mainWindow = this;
            InitializeComponent();
            authPanel.Visibility = Visibility.Visible;
        }
        public void OpenPage(Page pages)
        {
            frame.Navigate(pages);
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using var context = new AppDbContext();
                var user = context.User.FirstOrDefault(r => r.Login == Login.Text && r.Password == Password.Password);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль");
                    return;
                }
                else
                {
                    MainWindow.mainWindow.OpenPage(new Pages.Main());
                    authPanel.Visibility = Visibility.Collapsed;
                    FIO.Text= user.FIO;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (frame.CanGoBack)
                {
                    frame.GoBack();
                }
                else
                {
                    frame.Content = null;
                    authPanel.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}