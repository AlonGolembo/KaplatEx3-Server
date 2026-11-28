using Microsoft.EntityFrameworkCore;
using KaplatEx3_Server;
using KaplatEx3_Server.Data;

namespace KaplatEx3_Server.Repositories
{
    public class PostgresBookRepository : IBookRepository
    {
        private readonly AppDbContext _db;
        
        public PostgresBookRepository(AppDbContext db) 
        {
            _db = db;
        }

        // Insert a new book
        public async Task InsertAsync(Book book)
        {
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
        }

        // Get a signle book by ID
        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.id == id);
        }

        // Get list of books according to filters
        public async Task<List<Book>> GetFilteredAsync(string? author,
                                                       int? priceBiggerThan,
                                                       int? priceLessThan,
                                                       int? yearBiggerThan,
                                                       int? yearLessThan,
                                                       List<Genre>? genres)
        {
            // Initialize the Books list before any filter
            IQueryable<Book> query = _db.Books.AsNoTracking();

            if (!string.IsNullOrEmpty(author))
            {
                query = query.Where(b => string.Equals(b.author.ToLower(), author.ToLower()));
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

            List<Book> books = await query.ToListAsync();

            // Filter by Genres (Check if book has ANY of the given genres)
            if (genres != null && genres.Any())
            {
                books = books.Where(b => genres.All(g => b.genres.Contains(g))).ToList();
            }

            return books.OrderBy(b => b.title, StringComparer.OrdinalIgnoreCase).ToList();
        }

        // Checks if a book with given title exists in the DB
        public async Task<bool> ExistsByTitleAsync(string title)
        {
            return await _db.Books.AnyAsync(b => b.title.ToLower() == title.ToLower());
        }

        // Updates the price of the book with the given ID
        public async Task UpdatePriceAsync(int id, int newPrice)
        {
            await _db.Books.Where(b=> b.id == id).
                ExecuteUpdateAsync(s => s.SetProperty(b => b.price, newPrice));
        }

        // Delete the book with the given ID from the DB
        public async Task DeleteAsync(int id)
        {
            await _db.Books.Where(b => b.id == id).
                ExecuteDeleteAsync();
        }

        // Returns the biggest ID of a book in the DB
        public async Task<int> GetMaxIdAsync()
        {
            return await _db.Books.AnyAsync() ? await _db.Books.MaxAsync(b => b.id) : 0;
        }

        public async Task<int> GetCountAsync()
        {
            return await _db.Books.CountAsync();
        }
    }
}
