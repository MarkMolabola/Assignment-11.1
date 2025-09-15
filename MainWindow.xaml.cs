using System.Net.Http.Headers;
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
using Assignment_11._1.Data;
using Assignment_11._1.Models;
using Assignment_11._1.Services;

namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Book newBook = new Book();
        CRUD crud = new CRUD();

        public MainWindow()
        {
            InitializeComponent();

            BookDG.ItemsSource = Records.context.Books.ToList();
            AuthorDG.ItemsSource = Records.context.Authors.ToList();
            AddBookGrid.DataContext = newBook;
        }
        Book selectedBook;
        private void UpdateBookforEdit(object sender, RoutedEventArgs e)
        {
            selectedBook = (sender as FrameworkElement).DataContext as Book;
            UpdateBookGrid.DataContext = selectedBook;
        }
        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            var product = (sender as FrameworkElement).DataContext as Book;
            if (product != null)
            {
                crud.DeleteBook(product.ISBN);
               
                BookDG.ItemsSource = Records.context.Books.ToList();
                MessageBox.Show("Product Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Please select a product to delete.");
            }
        }
        private void AddBook(object sender, RoutedEventArgs e)
        {
            crud.AddBook(newBook);
            
            BookDG.ItemsSource = Records.context.Books.ToList();
            MessageBox.Show("Product Added Successfully");
            newBook = new Book();
            AddBookGrid.DataContext = newBook;
        }
        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            crud.UpdateBook(selectedBook.ISBN, selectedBook);
            BookDG.ItemsSource = Records.context.Books.ToList();
        }
    }
}