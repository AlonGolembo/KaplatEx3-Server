using KaplatEx3_Server;

namespace KaplatEx3_Server.Repositories
{
    public interface IBookRepository
    {
        Task InsertAsync(Book book);

        Task<Book?> GetByIdAsync(int id);

        Task<List<Book>> GetFilteredAsync(string? author, int? priceBiggerThan, int? priceLessThan, int? yearBiggerThan, int? yearLessThan, List<Genre>? genres);

        Task<bool> ExistsByTitleAsync(string title);

        Task UpdatePriceAsync(int id, int newPrice);

        Task DeleteAsync(int id);

        Task<int> GetMaxIdAsync();

        Task<int> GetCountAsync();
    }
}
