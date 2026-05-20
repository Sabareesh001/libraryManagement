using LibraryManagement.Exceptions;
using LibraryManagement.Models;
using LibraryManagement.Repositories;
using LibraryManagement.Validators;

namespace LibraryManagement.Services
{
    /// <summary>
    /// Service for managing books with validation.
    /// </summary>
    public class BookService : IService<Book>
    {
        private readonly IRepository<Book> _repository;
        private readonly BookValidator _validator;

        public BookService(IRepository<Book> repository)
        {
            _repository = repository;
            _validator = new BookValidator();
        }

        /// <summary>
        /// Gets all books from the database.
        /// </summary>
        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        /// <summary>
        /// Gets a book by ID. Throws EntityNotFoundException if not found.
        /// </summary>
        public async Task<Book?> GetByIdAsync(int id)
        {
            var book = await _repository.GetByIdAsync(id);
            if (book == null)
            {
                throw new EntityNotFoundException("Book", id);
            }
            return book;
        }

        /// <summary>
        /// Adds a new book after validating business rules.
        /// </summary>
        public async Task AddAsync(Book entity)
        {
            // Validate business rules
            _validator.Validate(entity);

            // Add to repository
            await _repository.AddAsync(entity);
        }
    }
}
