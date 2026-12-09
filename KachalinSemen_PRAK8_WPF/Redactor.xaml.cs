using KachalinSemen_PRAK8_WPF.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KachalinSemen_PRAK8_WPF
{
    /// <summary>
    /// Логика взаимодействия для Redactor.xaml
    /// </summary>
    public partial class Redactor : Window
    {
        public Trenirovka ob = null;
        bool gf = false;
        public Redactor(string type, Trenirovka _ob)
        {
            InitializeComponent();
            type_data.Text = $"Ввод данных тренировки ({type})";
            ob = _ob;
            if (ob == null)
            {
                ob = new Trenirovka();
                gf = true;
            }
            DataContext = ob;
        }
        private readonly string[] types_trenirovok =
        {
            "Силовая", "Кардио", "Функциональная", "Интервальная", "Восстановительная"
        };
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
            if(datePicker.SelectedDate <= DateTime.Now && types_trenirovok.Contains(typeTextBox.Text) && datePicker.SelectedDate.ToString() != "" && datePicker.SelectedDate != null && int.TryParse(minTextBox.Text,out int vals) && vals >= 0 && nagTextBox.Text.Length >= 3)
            {
                if(gf)
                    Trenirovka.listObj.Add(ob);

                string json = JsonSerializer.Serialize(Trenirovka.listObj);
                File.WriteAllText("save.txt",json);

                MainWindow G = new MainWindow();
                G.Show();
                this.Close();
            }
        }

        private void minTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
