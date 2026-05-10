using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaplatEx3_Server
{
    public class BookStore
    {
        private List<Book> _inverntory = new List<Book>();
        private int _nextId = 1; // Counter starts at 1

        public int AddBook(Book newBook)
        {
            newBook.id = _nextId; // Assign the ID to the newly added book
            _inverntory.Add(newBook); // Add the book the the book store (list)

            int assignedId = _nextId; 
            _nextId++; // Increment ID
            return assignedId; // Return the assigned ID
        }
    }
}
