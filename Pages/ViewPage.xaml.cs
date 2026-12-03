using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using trpo11.Classes;

namespace trpo11.Pages
{
    /// <summary>
    /// Логика взаимодействия для ViewPage.xaml
    /// </summary>
    public partial class ViewPage : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }


        public ObservableCollection<Product> Products { get; set; } = new();
        public int _fullCount = 0;
        public int FullCount { get => _fullCount; set => SetProperty(ref _fullCount, value); }
        public int _fullPrice = 0;
        public int FullPrice { get => _fullPrice; set => SetProperty(ref _fullPrice, value); }
        public ViewPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void CsvClick(object sender, RoutedEventArgs e)
        {
            LoaderFunc("csv", "C:\\Voroshilov_pr41\\trpo11\\file1.csv");
        }

        private void JsonClick(object sender, RoutedEventArgs e)
        {
            LoaderFunc("json", "C:\\Voroshilov_pr41\\trpo11\\file1.json");
        }

        private void LoaderFunc(string type, string filename)
        {
            try
            {
                CatalogFacade facade = new CatalogFacade();
                var data = facade.GetFullProducts(type, filename);
                Products.Clear();
                foreach (Product p in data.Products)
                {
                    Products.Add(p);
                }
                FullCount = data.Count;
                FullPrice = data.AllSum;
                DataContext = this;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Проблема с файлом: {ex}");
            }
        }
    }
}
