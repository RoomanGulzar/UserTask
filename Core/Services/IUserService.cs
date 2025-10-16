using Task.Core.Helpers.Pagination;
using Task.Data.Entities;

namespace Task.Core.Services
{
    public interface IUserService
    {
        Task<User?> AddAsync(User user);
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<PagedResult<User>> GetPagedUsers(PaginationModel model);
        Task<User?> UpdateAsync(User user);
    }
}