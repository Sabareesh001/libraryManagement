using LibraryManagement.Models;
using LibraryManagement.Repositories;

namespace LibraryManagement.Services
{
    public class MemberService : IService<Member>
    {
        private readonly IRepository<Member> _repository;

        public MemberService(IRepository<Member> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Member>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Member?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(Member entity)
        {
            await _repository.AddAsync(entity);
        }
    }
}
