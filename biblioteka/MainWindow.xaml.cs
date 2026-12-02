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
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace biblioteka
{
    /// <summary>
    /// Logika interakcji dla klasy MainWindow.xaml
    /// </summary>
    class book
    {
        public string Title { set; get; }
        public string Author{ set; get; }
        public string Date { set; get; }
        public string Category { set; get; }
        public bool IsAvailable { set; get; }
        public book(string title,string author,string date,string category,bool availability)
        {
            Title= title;
            Author= author;
            Category= category;
            Date= date;
            IsAvailable= availability;
        }
    }
    public partial class MainWindow : Window
    {
        List<book> books = new List<book>();
        public MainWindow()
        {
            InitializeComponent();
            Book_list.ItemsSource = books;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Szczegóły_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
