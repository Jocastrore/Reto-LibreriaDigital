using LibreriaDigitalApi.Data;
using LibreriaDigitalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibreriaDigitalApi.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
        }

        public void Delete(Book book)
        {
            _context.Books.Remove(book);
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task<IEnumerable<Book>> GetByUserIdAsync(int userId)
        {
            return await _context.Books
                            .Where(b => b.UserId == userId)
                            .ToListAsync();
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }

        public void Update(Book book)
        {
            _context.Entry(book).State = EntityState.Modified;
        }
    }
}