using LibraryManagement.Exceptions;
using LibraryManagement.Models;

namespace LibraryManagement.Validators
{
    /// <summary>
    /// Validator for Book entity business rules.
    /// </summary>
    public class BookValidator
    {
        public void Validate(Book book)
        {
            var errors = new List<ValidationError>();

            // Rule 1: Book title should not be empty
            if (string.IsNullOrWhiteSpace(book.Title))
            {
                errors.Add(new ValidationError("Title", "Book title should not be empty."));
            }

            // Rule 2: Author name should not be empty
            if (string.IsNullOrWhiteSpace(book.Author))
            {
                errors.Add(new ValidationError("Author", "Author name should not be empty."));
            }

            // Rule 3: Available copies should be greater than or equal to 0
            if (book.AvailableCopies < 0)
            {
                errors.Add(new ValidationError("AvailableCopies", "Available copies should be greater than or equal to 0."));
            }

            if (errors.Any())
            {
                throw new ValidationException("Book validation failed.", errors);
            }
        }
    }
}
