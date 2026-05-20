using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Repositories
{
    public class MemberRepository : IRepository<Member>
    {
        private readonly DataBaseContext _context;

        public MemberRepository(DataBaseContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllAsync()
        {
            return await _context.Members.ToListAsync();
        }

        public async Task<Member?> GetByIdAsync(int id)
        {
            return await _context.Members.FirstOrDefaultAsync(m => m.MemberId == id);
        }

        public async Task AddAsync(Member entity)
        {
            await _context.Members.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
    }
}
