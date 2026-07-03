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
using экзамен.Новая_папка;
using экзамен.Новая_папка1;

namespace экзамен
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ContextDB db;
        public MainWindow()
        {
            InitializeComponent();
            db = new ContextDB();
            db.Database.EnsureCreated();
            if (!db.users.Any())
            {
                db.users.Add(new User
                {
                    Login = "l",
                    Password = "1"
                });
                db.SaveChanges();
            }

        }

        private void EnterLogin_Click(object sender, RoutedEventArgs e)
        {
            if(LoginTextBox.Text == "")
            {
                MessageBox.Show("пустой логин");
                return;
            }

            if (PasswordPasswordBox.Password == "")
            {
                MessageBox.Show("пустой пароль");
                return;
            }

            var login = (from l in db.users where l.Login == LoginTextBox.Text  select l).FirstOrDefault();

            if(login == null)
            {
                MessageBox.Show("ошибка");
                return;
            }

            if(PasswordPasswordBox.Password == login.Password)
            {
                Glavnoe glavnoe = new Glavnoe();
                glavnoe.Show();
                this.Close();
            }

            else
            {
                MessageBox.Show("ошибка");
                return;
            }
        }
    }
}