using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        public bool? IsAvailable { set; get; }
        public book(string title,string author,string date,string category,bool? availability)
        {
            Title= title;
            Author= author;
            Category= category;
            Date= date;
            IsAvailable= availability;
        }
        public override string ToString()
        {
            return $"{Title} - {Author}";
        }
    }
    public partial class MainWindow : Window
    {
        ObservableCollection<book> books = new ObservableCollection<book>();
        public MainWindow()
        {
            InitializeComponent();
            Book_list.ItemsSource = books;
        }

        private string Get_Category()
        {
             if(Nauka.IsChecked == true)
            {
                return "Nauka";
            }
            else if (Informatyka.IsChecked == true)
            {
                return "Informatyka";
            }
            else if (Historia.IsChecked == true)
            {
                return "Historia";
            }
            else if (Literatura.IsChecked == true)
            {
                return "Literatura";
            }
            return "N/A";
        }


        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if(Title.Text=="" || Autor.Text=="" || Year.Text =="" || Get_Category() =="N/A")
            {
                return;
            }
            books.Add(new book(Title.Text, Autor.Text, Year.Text, Get_Category(), Available.IsChecked));
            return;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Szczegóły_Click(object sender, RoutedEventArgs e)
        {
            if (Book_list.SelectedIndex == -1)
            {
                MessageBox.Show("nie wybrałeś nic", "Ojoj");
                return
            ;
            }
            book this_b = books[Book_list.SelectedIndex];
            MessageBox.Show($"{this_b.ToString()}\n {Get_Category()} \n {this_b.Date}", "Szczegóły");
            return;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            foreach(book Book in books)
            {
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (Book_list.SelectedIndex == -1)
            {
                MessageBox.Show("nie wybrałeś nic", "Ojoj");
                return
            ;
            }
            books.RemoveAt(Book_list.SelectedIndex);
        }
    }
}
