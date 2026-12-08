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

namespace WpfApp6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> logins = new List<string> { "user1", "user18", "Balakin", "admin", "papoy" };
        List<string> passwords = new List<string> { "user1", "user3", "777", "12345678", "papin" };
        List<int> age = new List<int> { 7, 18, 20, 30, 75};
        string[] books = { "Война и мир", "Ромео и джульета", "Отцы и дети", "Маргарита", 
            "Собачье сердце", "Гамлет"};
        public MainWindow()
        {
            InitializeComponent();
        }
        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            int error = 0;
            string login = login_text.Text;
            string password = pasword_text.Text;

            for (int i = 0; i < logins.Count; i++) 
            {
                if (logins[i] == login && passwords[i] == password)
                {
                    error = i;
                    break;
                }
                else
                {
                    error = 5;
                }
            }

            if (error == 5) { helper.Text = "вы чтото ввели на так"; }
            else
            {
                panel_login.Visibility = Visibility.Collapsed;
                panel_user.Visibility = Visibility.Visible;

                if (error < 3 || error > 4)
                {
                    int spis = 0;
                    if (age[error] >= 18)
                    {
                        spis = 3;
                    }
                    
                    zakrep.Text = logins[error] + "\n Закрепленые книги";
                    book.Text = books[spis] + "\n" + books[spis + 1] + "\n" + books[spis + 2];
                }
                else
                {
                    zakrep.Text = logins[error];
                    admin_book1.Text = "";
                    foreach (string i in books)
                    {
                        if (i != "")
                        {
                            admin_book1.Text += i + " \n";
                        }
                    }

                }
            }
        }
        private void create_Btn(object sender, RoutedEventArgs e)
        {
            panel_login.Visibility = Visibility.Collapsed;
            create_panel.Visibility = Visibility.Visible;
            
        }
        private void Exit(object sender, RoutedEventArgs e)
        {
            panel_login.Visibility = Visibility.Visible;
            panel_user.Visibility = Visibility.Collapsed;
            create_panel.Visibility = Visibility.Collapsed;
        }
        private void create(object sender, RoutedEventArgs e)
        {
            string login = login_text_crea.Text;
            string password = pasword_text_crea.Text;
            string age = age_int_crea.Text;

            Convert.ToInt32 (age);


        }
    }
}