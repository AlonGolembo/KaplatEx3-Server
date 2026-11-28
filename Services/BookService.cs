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

        // Public methods used by endpoints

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

        public async Task<Book?> GetBookByIdAsync(int id, PersistenceMethod method)
        {
            return await SelectRepository(method).GetByIdAsync(id);
        }

        public async Task<List<Book>> GetFilteredBooksAsync(string? author, int? priceBiggerThan, int? priceLessThan,
            int? yearBiggerThan, int? yearLessThan, List<Genre>? genres, PersistenceMethod method)
        {
            return await SelectRepository(method).GetFilteredAsync(author, priceBiggerThan, priceLessThan, yearBiggerThan, yearLessThan, genres);
        }

        public async Task<int> UpdateBookPriceAsync(int id, int newPrice, PersistenceMethod method)
        {
            if (!await IsBookInDB(id, method))
            {
                return -1;
            }

            if(!IsPricePositive(newPrice))
            {
                return -2;
            }

            var book = await SelectRepository(method).GetByIdAsync(id);
            var oldPrice = book.price;
            await SelectRepository(method).UpdatePriceAsync(id, newPrice);

            return oldPrice;
        }

        public async Task<int> DeleteBookFromDBAsync(int id, PersistenceMethod method)
        {
            if (!await IsBookInDB(id, method))
            {
                return -1;
            }

            await SelectRepository(method).DeleteAsync(id);
            return await GetBooksCountAsync(method);
        }

        public async Task<int> GetBooksCountAsync(PersistenceMethod method)
        {
            return await SelectRepository(method).GetCountAsync();
        }

        // Private helper methods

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

        private async Task<bool> IsBookInDB(int id, PersistenceMethod method)
        {
            return await SelectRepository(method).GetByIdAsync(id) != null;
        }

        private IBookRepository SelectRepository(PersistenceMethod method)
        {
            return method == PersistenceMethod.POSTGRES ? _postgresRepository : _mongoRepository;
        }
    }
}
