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

namespace aplikacjadesktopowa7
{
    
    
    
    public partial class MainWindow : Window
    {
        private string lastHaslo = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
        }

        private string GeneratePassword()
        {
            int ilosc = int.Parse(textBoxIlosc.Text);
            var sb = new StringBuilder(ilosc);
            char[] litery = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            char[] cyfry = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            char[] literyDuze = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
            char[] znakiSpecjalne = { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '_', '+', '-', '=' };
            var rnd = new Random();

            for (int i = 0; i < ilosc; i++)
            {
                char[] zestaw = i switch
                {
                    0 when IfWielkie.IsChecked == true => literyDuze,
                    1 when IfCyfry.IsChecked == true => cyfry,
                    2 when IfZnaki.IsChecked == true => znakiSpecjalne,
                    _ => litery
                };
                sb.Append(zestaw[rnd.Next(zestaw.Length)]);
            }

            return sb.ToString();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            lastHaslo = GeneratePassword();
            MessageBox.Show(lastHaslo);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(lastHaslo))
            {
                lastHaslo = GeneratePassword();
            }

            MessageBox.Show(
                "Dane pracownika: " + imie.Text + " " + nazwisko.Text + " " + stanowisko.SelectedValue?.ToString() + " Hasło: " + lastHaslo);
        }
    }
}