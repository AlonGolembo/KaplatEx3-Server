using KaplatEx3_Server.Repositories;
using System.Threading.Tasks;

namespace KaplatEx3_Server.Services
{
    public class BookService
    {
        private readonly IBookRepository _postgresRepository;
        private readonly IBookRepository _mongoRepository;
        private readonly IdCounter _idCounter;

        public BookService (IBookRepository postgresRepository, IBookRepository mongoRepository, IdCounter idCounter)
        {
            _postgresRepository = postgresRepository;
            _mongoRepository = mongoRepository;
            _idCounter = idCounter;
        }

        public async Task<int> AddBookAsync(Book newBook)
        {
            if (await IsTitleDuplicated(newBook.title))
            {
                return -1;
            }

            if(!(IsYearValid(newBook.year)))
            {
                return -2;
            }

            if (!IsPricePositive(newBook.price))
            {
                return -3;
            }

            newBook.id = _idCounter.Next(); // Assign the ID to the newly added book
            await _postgresRepository.InsertAsync(newBook); // Add the book the the Postrgres 
            try
            {
                await _mongoRepository.InsertAsync(newBook);
            }
            catch (Exception ex)
            {
                LogManager.BooksLogger.Error($"Failed to insert book id {newBook.id} into Mongo: {ex.Message}");
            }

            return newBook.id; // Return the assigned ID
        }

        private bool IsYearValid(int year)
        {
            return 1940 <= year && year <= 2100;
        }

        private bool IsPricePositive(int price)
        {
            return price > 0;
        }

        private async Task<bool> IsTitleDuplicated(string title)
        {
            return (await _postgresRepository.ExistsByTitleAsync(title));
        }
    }
}
