using Assignment_11._1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Data
{
    public class BookContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
       
            optionsBuilder.UseSqlite("data source=books.db");
       
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(GetBooks());
            modelBuilder.Entity<Author>().HasData(GetAuthors());
            base.OnModelCreating(modelBuilder);

        }
        private Book[] GetBooks()
        {
            return new Book[]
            {
                new Book { ISBN = 1, Title = "Book One", AuthorId = 1, Year = 2001 },
                new Book { ISBN = 2, Title = "Book Two", AuthorId = 1, Year = 2002 },
                new Book { ISBN = 3, Title = "Book Three", AuthorId = 2, Year = 2003 },
                new Book { ISBN = 4, Title = "Book Four", AuthorId = 2, Year = 2004 },
                new Book { ISBN = 5, Title = "Book Five", AuthorId = 3, Year = 2005 }
            };
        }
        private Author[] GetAuthors()
        {
            return new Author[]
            {
                new Author { AuthorId = 1, Name = "Charles Dickens" },
                new Author { AuthorId = 2, Name = "Jane Austen" },
                new Author { AuthorId = 3, Name = "Mark Twain" }
            };
        }
    }

}
