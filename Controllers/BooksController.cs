using Microsoft.AspNetCore.Mvc;
using LibreriaDigitalApi.Models;
using LibreriaDigitalApi.Repositories;
using System.ComponentModel.DataAnnotations;

namespace LibreriaDigitalApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class BooksController : ControllerBase
    {

        private readonly IBookRepository _bookRepository;
        private readonly IUserRepository _userRepository;

        public BooksController(IBookRepository bookRepository, IUserRepository userRepository)
        {
            _bookRepository = bookRepository;
            _userRepository = userRepository;
        }


        [HttpPost("users/{userId}/books")]
        public async Task<ActionResult<Book>> AddBookToUser(int userId, Book book)
        {

            if (await _userRepository.GetByIdAsync(userId) == null)
            {
                return NotFound("Usuario no encontrado.");
            }
            book.UserId = userId;
            book.User = null;

            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();

            return CreatedAtAction("GetBook", new { bookId = book.Id }, book);
        }

        [HttpGet("users/{userId}/books")]
        public async Task<ActionResult<IEnumerable<Book>>> GetUserBooks(int userId)
        {
            if (await _userRepository.GetByIdAsync(userId) == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            var books = await _bookRepository.GetByUserIdAsync(userId);
            return Ok(books);
        }

        [HttpGet("books/{bookId}")]
        public async Task<ActionResult<Book>> GetBook(int bookId)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                return NotFound("Libro no encontrado.");
            }
            return book;
        }

        [HttpPut("books/{bookId}")]
        public async Task<IActionResult> UpdateBook(int bookId, Book book)
        {
            if (bookId != book.Id)
            {
                return BadRequest("El ID no coincide.");
            }

            var existingBook = await _bookRepository.GetByIdAsync(bookId);
            if (existingBook == null)
            {
                return NotFound("Libro no encontrado.");
            }


            existingBook.Titulo = book.Titulo;
            existingBook.Autor = book.Autor;
            existingBook.AnoPublicacion = book.AnoPublicacion;
            existingBook.ImagenPortada = book.ImagenPortada;

            _bookRepository.Update(existingBook);
            await _bookRepository.SaveChangesAsync();

            return NoContent();
        }

        public class RatingRequest
        {
            [Range(1, 5)]
            public int Calificacion { get; set; }
            public string? Resena { get; set; }
        }

        [HttpPut("books/{bookId}/rate")]
        public async Task<IActionResult> RateBook(int bookId, [FromBody] RatingRequest ratingRequest)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                return NotFound("Libro no encontrado.");
            }

            book.Calificacion = ratingRequest.Calificacion;
            book.Resena = ratingRequest.Resena;

            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("books/{bookId}")]
        public async Task<IActionResult> DeleteBook(int bookId)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                return NotFound("Libro no encontrado.");
            }

            _bookRepository.Delete(book);
            await _bookRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}