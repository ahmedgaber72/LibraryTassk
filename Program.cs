namespace LibraryTassk
{
    public class Book
    {
        string title;
        string author;
        int ISBN;
        bool availability;

        public Book(string title, string author, int iSBN, bool availability = true)
        {
            this.title = title;
            this.author = author;
            ISBN = iSBN;
            this.availability = availability;
        }

        // i did the getters and setters by old way that i know from java as the another way is explained in lecture 7 not 6
        public void setTitle(string title)
        {
            this.title = title;
        }
        public void setAuthor(string author)
        {
            this.author = author;
        }
        public void setISBN(int ISBN)
        {
            this.ISBN = ISBN;
        }
        public void setAvailability(bool availability)
        {
            this.availability = availability;
        }
        public string getTitle()
        {
            return this.title;
        }
        public string getAuthor()
        {
            return this.author;
        }
        public int getISBN()
        {
            return this.ISBN;
        }
        public bool isAvailability()
        {
            return this.availability;
        }





    }
    class Library
    {
        List<Book> books;

        public Library()
        {
            this.books = new();
        }
        public void AddBook(Book book)
        {
            this.books.Add(book);
        }
        public Book? SearchBook(string title)
        {
            for (int i = 0; i < this.books.Count; i++)
            {
                if (this.books[i].getTitle().ToLower() == title.ToLower())
                {

                    return books[i];
                }

            }
            return null;

        }

        public bool BorrowBook(string title)
        {
            Book? book = SearchBook(title);
            if (book == null || !book.isAvailability())
            {
                return false;

            }
            book.setAvailability(false);
            return true;

        }
        public bool ReturnBook(string title)
        {
            Book? book = SearchBook(title);
            if (book == null || book.isAvailability())
            {
                return false;
            }
            book.setAvailability(true);
            return true;

        }


    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            // Adding books to the library
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", 12345, true));
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", 1234, true));
            library.AddBook(new Book("1984", "George Orwell", 123, true));

            // Searching and borrowing books
            Console.WriteLine("Searching and borrowing books...");
            Console.WriteLine(library.BorrowBook("The Great Gatsby"));
            Console.WriteLine(library.BorrowBook("1984"));
            Console.WriteLine(library.BorrowBook("Harry Potter")); // This book is not in the library

            // Returning books
            Console.WriteLine("\nReturning books...");
            library.ReturnBook("Gatsby");
            library.ReturnBook("Harry Potter"); // This book is not borrowed

            Console.ReadLine();

        }
    }
}
