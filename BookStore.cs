using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaplatEx3_Server
{
    public class BookStore
    {
        private List<Book> _inventory = new List<Book>();
        private int _nextId = 1; // Counter starts at 1

        public int AddBook(Book newBook)
        {

            // Check if the new books title already exists
            if (IsTitleDuplicate(newBook.title))
            {
                return -1;
            }

            // Check if the new books year is valid or not
            if (!IsYearValid(newBook.year))
            {
                return -2;
            }

            if (!IsPricePositive(newBook.price))
            {
                return -3;
            }

            newBook.id = _nextId; // Assign the ID to the newly added book
            _inventory.Add(newBook); // Add the book the the book store (list)

            int assignedId = _nextId; 
            _nextId++; // Increment ID
            return assignedId; // Return the assigned ID
        }

        private bool IsTitleDuplicate(string title)
        {
            foreach (Book b in _inventory)
            {
                if (b.title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    return true; // Title is duplicated
                }
            }
            
            return false; // Title isn't duplicated
        }

        private bool IsYearValid(int year)
        {
            return 1940 <= year && year <= 2100;
            
        }

        private bool IsPricePositive(int price)
        {
            return price > 0;
        }

        // Filter books method for GET
        public List<Book> GetFilteredBooks(string? author, int? priceBiggerThan, int? priceLessThan, int? yearBiggerThan, int? yearLessThan, List<Genre>? genres)
        {
            IEnumerable<Book> query = _inventory; // Start with the full inventory

            if (!string.IsNullOrEmpty(author)) // Filter by Author(Full and case -insensitive)
            {
                query = query.Where(b => b.author.Equals(author, StringComparison.OrdinalIgnoreCase));
            }

            // Filter by Price (>= and <=)
            if (priceBiggerThan.HasValue) 
            {
                query = query.Where(b => b.price >= priceBiggerThan.Value);
            }

            if (priceLessThan.HasValue)
            {
                query = query.Where(b => b.price <= priceLessThan.Value);
            }

            // Filter by Year (>= and <=)
            if (yearBiggerThan.HasValue)
            {
                query = query.Where(b => b.year >= yearBiggerThan.Value);
            }

            if (yearLessThan.HasValue)
            {
                query = query.Where(b => b.year <= yearLessThan.Value);
            }

            // Filter by Genres (Check if book has ANY of the given genres)
            if (genres!=null && genres.Any())
            {
                var genreSet = new HashSet<Genre>(genres);
                query = query.Where(b => genres.All(g => b.genres.Contains(g)));
            }

            // Sorting: Always sort by title ascending, case-insensitive
            return query.OrderBy(b => b.title, StringComparer.OrdinalIgnoreCase).ToList();
        }
        public Book? GetBookById (int id)
        {
            return _inventory.FirstOrDefault(b => b.id == id);
        }

        public int UpdateBookPrice (int id, int newPrice)
        {
            var book = _inventory.FirstOrDefault(b => b.id == id);

            if(book == null)
            {
                return -1;
            }

            if (newPrice <= 0)
            {
                return -2;
            }
            var oldPrice = book.price;
            book.price = newPrice;

            return oldPrice;
        }

        public int DeleteBookFromInventory(int id)
        {
            var book = _inventory.FirstOrDefault(b => b.id == id);

            if(book == null)
            {
                return -1;
            }

            _inventory.Remove(book);

            return _inventory.Count;
        }

        public int GetTotalBookCount()
        {
            return this._inventory.Count;
        }

        internal int GetNextId()
        {
            return this._nextId;
        }
    }
}
