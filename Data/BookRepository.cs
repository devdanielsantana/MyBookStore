using MyBookStore.Models;

namespace MyBookStore.Data
{
    public static class BookRepository
    {
        public static List<Book> Books = new List<Book>
        {
            new Book { Id = 0, Title = "Clean Code", Author = "Robert Martin", Gender = "Programming", Stock = 10 },
            new Book { Id = 1, Title = "The Pragmatic Programmer", Author = "Andy Hunt", Gender = "Programming", Stock = 5 },
            new Book { Id = 2, Title = "1984", Author = "George Orwell", Gender = "Fiction", Stock = 8 },
            new Book { Id = 3, Title = "The Manager's Path", Author = "Camille Fournier", Gender = "Leadership", Stock = 6 }
        };
    }
}
