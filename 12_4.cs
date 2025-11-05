using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App12_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("978-5-6041581-3-5", "Адам и Ева", "Скульская М.");
            Book book2 = new Book("978-5-04-225988-3", "A Sinistra", "Пелевин В. О.");

            book1.BookInfo();
            book2.BookInfo();
            book1.title = "Адам и Еве (Новое издание)";
            book1.author = "Скульская";
            // book1.isbn = "978-5-6041581-3-4"; Ошибка из-за защиты данных.
            Console.WriteLine("Измененная первая книга: ");
            book1.BookInfo();
        }
    }
    class Book
    {
        private readonly string isbn;
        public string title { get; set; }
        public string author { get; set; }
        public Book(string isbn, string title, string author)
        {
            this.isbn = isbn;
            this.title = title;
            this.author = author;
        }
        public void BookInfo()
        {
            Console.WriteLine($"Название книги: {title}");
            Console.WriteLine($"Автор книги: {author}");
            Console.WriteLine($"Номер ISBN: {isbn}");
            Console.WriteLine("--------------------");
        }
    }
}
