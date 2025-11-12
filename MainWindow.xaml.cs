using System.Windows;
using System.Windows.Navigation;
using UI_Design_Practice_3.Pages;

namespace UI_Design_Practice_3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            fr_content.Navigate(new Autho());
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (fr_content.CanGoBack)
            {
                fr_content.GoBack();
            }
        }

        private void fr_content_Navigated(object sender, NavigationEventArgs e)
        {
            btnBack.Visibility = fr_content.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}