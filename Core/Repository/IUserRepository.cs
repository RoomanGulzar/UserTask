using Task.Data.Entities;

namespace Task.Core.Repository
{
    public interface IUserRepository
    {
        Task<User?> AddAsync(User user);
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<(IEnumerable<User> Users, int TotalCount)> GetPagedUsersAsync(int pageNumber, int pageSize, string? search = null);
        Task<User?> UpdateAsync(User user);
    }
}