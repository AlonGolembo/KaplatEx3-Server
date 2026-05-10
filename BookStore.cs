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
    }
}
