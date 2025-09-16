using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Home_Work_3_DB.Models
{
    internal class MyFunc
    {
        public static void AddBook()
        {
            Console.WriteLine("Enter book name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter author name: ");
            string author = Console.ReadLine();            
            Console.WriteLine("Enter genre: ");
            string genre = Console.ReadLine();
            Console.WriteLine("Enter year of publication: ");
            int year = Convert.ToInt32(Console.ReadLine());
            using (ApplicationContext db = new ApplicationContext())
            {
                Library book = new Library { Name = name, Author = author, Genre = genre, Year = year };
                db.Books.Add(book);
                db.SaveChanges();
                Console.WriteLine("Book added.");
            }
        }

        public static void ShowAllBooks()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var books = db.Books.ToList();
                foreach (var book in books)
                {
                    Console.WriteLine($"ID: {book.Id}, Name: {book.Name}, Author: {book.Author}, Genre: {book.Genre}, Year: {book.Year}");
                }
            }
        }

        public static void SearchBookByAuthor()
        {
            Console.WriteLine("Enter author name to search: ");
            string author = Console.ReadLine();
            using (ApplicationContext db = new ApplicationContext())
            {
                var books = db.Books.Where(b => b.Author.Contains(author)).ToList();
                foreach (var book in books)
                {
                    Console.WriteLine($"ID: {book.Id}, Name: {book.Name}, Author: {book.Author}, Genre: {book.Genre}, Year: {book.Year}");
                }
            }
        }

        public static void UpdateBook()
        {
            Console.WriteLine("Enter book ID to update: ");
            int id = Convert.ToInt32(Console.ReadLine());
            using (ApplicationContext db = new ApplicationContext())
            {
                var book = db.Books.FirstOrDefault(b => b.Id == id);
                if (book != null)
                {
                    Console.WriteLine("Enter new book name (leave empty to keep current): ");
                    string name = Console.ReadLine();
                    if (!string.IsNullOrEmpty(name))
                    {
                        book.Name = name;
                    }
                    Console.WriteLine("Enter new author name (leave empty to keep current): ");
                    string author = Console.ReadLine();
                    if (!string.IsNullOrEmpty(author))
                    {
                        book.Author = author;
                    }
                    Console.WriteLine("Enter new genre (leave empty to keep current): ");
                    string genre = Console.ReadLine();
                    if (!string.IsNullOrEmpty(genre))
                    {
                        book.Genre = genre;
                    }
                    Console.WriteLine("Enter new year of publication (leave empty to keep current): ");
                    string yearInput = Console.ReadLine();
                    if (int.TryParse(yearInput, out int year))
                    {
                        book.Year = year;
                    }
                    db.Books.Update(book);
                    db.SaveChanges();
                    Console.WriteLine("Book updated.");
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }
            }
        }

        public static void DeleteBook()
        {
            Console.WriteLine("Enter book ID to delete: ");
            int id = Convert.ToInt32(Console.ReadLine());
            using (ApplicationContext db = new ApplicationContext())
            {
                var book = db.Books.FirstOrDefault(b => b.Id == id);
                if (book != null)
                {
                    db.Books.Remove(book);
                    db.SaveChanges();
                    Console.WriteLine("Book deleted.");
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }
            }
        }
    }
}
