using Assignment_11._1.Models;
using Assignment_11._1.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Services
{
    public class CRUD
    {
        public void AddBook(Book book)
        {
            Records.context.Books.Add(book);
            Records.context.SaveChanges();
        }
        public List<Book> GetAllBooks()
        {
            return Records.context.Books.ToList();
        }
        public Book GetBookByISBN(int isbn)
        {
            return Records.context.Books.Find(isbn);
        }
        public void DeleteBook(int isbn)
        {
            var book = Records.context.Books.Find(isbn);
            if (book != null)
            {
                Records.context.Books.Remove(book);
                Records.context.SaveChanges();
            }
        }
        public void UpdateBook(int ISBN, Book updatedBook)
        {
            var existingBook = Records.context.Books.Find(ISBN);
            if (existingBook != null)
            {
                existingBook.Title = updatedBook.Title;
                existingBook.Author = updatedBook.Author;
                existingBook.Year = updatedBook.Year;
                Records.context.SaveChanges();
            }
        }
    }
}
