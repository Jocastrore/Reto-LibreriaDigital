using LibreriaDigitalApi.Models;

namespace LibreriaDigitalApi.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetByUserIdAsync(int userId);
        Task<Book?> GetByIdAsync(int id); 
        Task AddAsync(Book book); 
        void Update(Book book); 
        void Delete(Book book);
        Task<bool> SaveChangesAsync(); 
    }
}