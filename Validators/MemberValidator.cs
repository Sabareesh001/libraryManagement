using LibraryManagement.Exceptions;
using LibraryManagement.Models;

namespace LibraryManagement.Validators
{
    /// <summary>
    /// Validator for Member entity business rules.
    /// </summary>
    public class MemberValidator
    {
        public void Validate(Member member)
        {
            var errors = new List<ValidationError>();

            // Rule 4: Member full name should not be empty
            if (string.IsNullOrWhiteSpace(member.FullName))
            {
                errors.Add(new ValidationError("FullName", "Member full name should not be empty."));
            }

            // Rule 5: Email should not be empty
            if (string.IsNullOrWhiteSpace(member.Email))
            {
                errors.Add(new ValidationError("Email", "Email should not be empty."));
            }

            // Rule 6: Phone number should not be empty
            if (string.IsNullOrWhiteSpace(member.PhoneNumber))
            {
                errors.Add(new ValidationError("PhoneNumber", "Phone number should not be empty."));
            }

            if (errors.Any())
            {
                throw new ValidationException("Member validation failed.", errors);
            }
        }
    }
}
