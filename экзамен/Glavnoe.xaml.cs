using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using экзамен.Новая_папка;
using экзамен.Новая_папка1;

namespace экзамен
{
    /// <summary>
    /// Логика взаимодействия для Glavnoe.xaml
    /// </summary>
    public partial class Glavnoe : Window
    {
        ContextDB db;
        public Glavnoe()
        {
            InitializeComponent();
            db = new ContextDB();
            db.Database.EnsureCreated();
            LoadAllData();
        }

        private void LoadAllData()
        {
            dt.ItemsSource = db.employees.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if(NameTextBox.Text == "")
            {
                MessageBox.Show("введите имя");
                return;
            }

            if (CashTextBox.Text == "")
            {
                MessageBox.Show("введите зарплату");
                return;
            }

            if (HireDatePicker.Text == "")
            {
                MessageBox.Show("введите дату");
                return;
            }

            if (PositionIdTextBox.Text == "")
            {
                MessageBox.Show("введите Id должности");
                return;
            }

            try
            {
                Employee employee = new Employee()
                {
                    Name = NameTextBox.Text,
                    Cash = Convert.ToDecimal(CashTextBox.Text),
                    HireDate = Convert.ToDateTime(HireDatePicker.Text),
                    PositionId = Convert.ToInt32(PositionIdTextBox.Text),
                };
                db.employees.Add(employee);
                db.SaveChanges();
                LoadAllData();
            }

            catch 
            {
                MessageBox.Show("Ошибка");
                return;
            }

        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dt.SelectedItem is not Employee selected)
            {
                MessageBox.Show("Ошибка");
                return;
            }

            try
            {
                db.employees.Remove(selected);
                db.SaveChanges();
                LoadAllData();
            }

            catch
            {
                MessageBox.Show("Ошибка");
                return;
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if(dt.SelectedItem is not Employee selected)
            {
                MessageBox.Show("Ошибка");
                return;
            }

            if (NameTextBox.Text == "")
            {
                MessageBox.Show("введите имя");
                return;
            }

            if (CashTextBox.Text == "")
            {
                MessageBox.Show("введите зарплату");
                return;
            }

            if (HireDatePicker.Text == "")
            {
                MessageBox.Show("введите дату");
                return;
            }

            if (PositionIdTextBox.Text == "")
            {
                MessageBox.Show("введите Id должности");
                return;
            }

            try
            {

                selected.Name = NameTextBox.Text;
                selected.Cash = Convert.ToDecimal(CashTextBox.Text);
                selected.HireDate = Convert.ToDateTime(HireDatePicker.Text);
                selected.PositionId = Convert.ToInt32(PositionIdTextBox.Text);

                db.SaveChanges();
                LoadAllData();
            }

            catch
            {
                MessageBox.Show("Ошибка");
                return;
            }
        }

        private void Filtr_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var filtr = (from f in db.employees where f.Cash == Convert.ToDecimal(FiltrTextBox.Text) select f).ToList();
                dt.ItemsSource = filtr;
            }

            catch
            {
                MessageBox.Show("Ошибка");
                return;
            }
        }

        private void dt_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dt.SelectedItem is Employee selected)
            {
                NameTextBox.Text = selected.Name;
                CashTextBox.Text = selected.Cash.ToString();
                HireDatePicker.Text = selected.HireDate.ToString();
                PositionIdTextBox.Text = selected.PositionId.ToString();
            }
        }
    }
}
