using Books;
namespace BookContainers
{
    public class BookContainer
    {
        private Book[] books;
        public BookContainer(Book[] books)
        {
            this.books = books;
        }
        public void SortBooks(BookComparison comparison)
        {
            if (comparison == null)
                throw new ArgumentNullException(nameof(comparison));
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - i - 1; j++)
                {
                    if (comparison(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }
        public void PrintBooks()
        {
            Console.WriteLine("Список книг:");
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
            Console.WriteLine();
        }
    }
}
