using LibraryManagement.Exceptions;
using LibraryManagement.Models;
using LibraryManagement.Repositories;
using LibraryManagement.Validators;

namespace LibraryManagement.Services
{
    /// <summary>
    /// Service for managing members with validation.
    /// </summary>
    public class MemberService : IService<Member>
    {
        private readonly IRepository<Member> _repository;
        private readonly MemberValidator _validator;

        public MemberService(IRepository<Member> repository)
        {
            _repository = repository;
            _validator = new MemberValidator();
        }

        /// <summary>
        /// Gets all members from the database.
        /// </summary>
        public async Task<IEnumerable<Member>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        /// <summary>
        /// Gets a member by ID. Throws EntityNotFoundException if not found.
        /// </summary>
        public async Task<Member?> GetByIdAsync(int id)
        {
            var member = await _repository.GetByIdAsync(id);
            if (member == null)
            {
                throw new EntityNotFoundException("Member", id);
            }
            return member;
        }

        /// <summary>
        /// Adds a new member after validating business rules.
        /// </summary>
        public async Task AddAsync(Member entity)
        {
            // Validate business rules
            _validator.Validate(entity);

            // Add to repository
            await _repository.AddAsync(entity);
        }
    }
}
