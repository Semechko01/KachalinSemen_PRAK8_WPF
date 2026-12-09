using KachalinSemen_PRAK8_WPF.Models;
using System.Text;
using System.Windows;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace KachalinSemen_PRAK8_WPF
{
   
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();

            if(File.Exists("save.txt"))
            {
                Trenirovka.listObj = JsonSerializer.Deserialize<List<Trenirovka>>(File.ReadAllText("save.txt"));
            }

            for(int i =0;i<Trenirovka.listObj.Count;i++)
            {
                listViewTren.Items.Add(Trenirovka.listObj[i].ViewItem);
            }
        }
        void update()
        {
            listViewTren.Items.Clear();
            for (int i = 0; i < Trenirovka.listObj.Count; i++)
            {
                listViewTren.Items.Add(Trenirovka.listObj[i].ViewItem);
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            listViewTren.Items.Clear();
            Redactor win = new Redactor("Создание",null);
            win.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if(listViewTren.SelectedIndex == -1)
            {
                MessageBox.Show("Вы не выбрали не одной тренировки для изменений");
                return;
            }
            
            Redactor win = new Redactor("Изменение", Trenirovka.listObj[listViewTren.SelectedIndex]);
            listViewTren.Items.Clear();
            win.ShowDialog();
            this.Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (listViewTren.SelectedIndex == -1)
            {
                MessageBox.Show("Вы не выбрали не одной тренировки для удаления");
                return;
            }
            Trenirovka.listObj.RemoveAt(listViewTren.SelectedIndex);
            update();
        }
    }
}