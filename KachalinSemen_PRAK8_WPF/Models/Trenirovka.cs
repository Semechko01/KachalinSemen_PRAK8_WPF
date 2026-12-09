using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Xml.Linq;

namespace KachalinSemen_PRAK8_WPF.Models
{
    public class Trenirovka : INotifyPropertyChanged
    {
        public static List<Trenirovka> listObj = new List<Trenirovka>();


        private DateTime? date = DateTime.Now;
        private string type = "";
        private int min = 0;
        private string nagruzka = "";
        private string opisanie = "";

        public Trenirovka()
        {      
            obj5_1.SetBinding(TextBlock.TextProperty, new Binding(nameof(Type)) { Source = this });
            obj5_2.SetBinding(TextBlock.TextProperty, new Binding(nameof(Nagruzka)) { Source = this });
            obj5_3.SetBinding(TextBlock.TextProperty, new Binding(nameof(Opisanie)) { Source = this });

            
            obj6_1.SetBinding(TextBlock.TextProperty, new Binding(nameof(Date)) { Source = this });
            obj6_2.SetBinding(TextBlock.TextProperty, new Binding(nameof(Min)) { Source = this});

            
            obj5.Children.Add(obj5_1);
            obj5.Children.Add(obj5_2);
            obj5.Children.Add(obj5_3);

            obj6.Children.Add(obj6_1);
            obj6.Children.Add(obj6_2);

            obj4.Children.Add(obj5);
            obj4.Children.Add(obj6);

            obj3.Content = obj4;
            obj2.Children.Add(obj3);
            ViewItem.Content = obj2;
        }

        public DateTime? Date
        {
            get => date;
            set
            {
                if (date != value)
                {
                    date = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Type
        {
            get => type;
            set
            {
                if (type != value)
                {
                    type = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Min
        {
            get => min;
            set
            {
                if (min != value)
                {
                    min = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Nagruzka
        {
            get => nagruzka;
            set
            {
                if (nagruzka != value)
                {
                    nagruzka = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Opisanie
        {
            get => opisanie;
            set
            {
                if (opisanie != value)
                {
                    opisanie = value;
                    OnPropertyChanged();
                }
            }
        }
        public ListViewItem ViewItem = new ListViewItem();
        public StackPanel obj2 = new StackPanel() { Height = 80, Width = 770};
        public Label obj3 = new Label() { BorderBrush = System.Windows.Media.Brushes.Black, BorderThickness=new Thickness(1,1,1,1),Height=80};
        public StackPanel obj4 = new StackPanel() { Orientation = Orientation.Horizontal};
        public StackPanel obj5 = new StackPanel() { Width=450};
        public TextBlock obj5_1 = new TextBlock() { FontSize = 18 };
        public TextBlock obj5_2 = new TextBlock();
        public TextBlock obj5_3 = new TextBlock();
        public StackPanel obj6 = new StackPanel() { Width = 300 };
        public TextBlock obj6_1 = new TextBlock() { TextAlignment = TextAlignment.Right };
        public TextBlock obj6_2 = new TextBlock() { TextAlignment = TextAlignment.Right };

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
