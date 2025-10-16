using Task.Core.DTO;
using Task.Core.Helpers.Pagination;
using Task.Data.Entities;

namespace Task.Core.Services
{
    public interface IUserService
    {
        Task<User?> AddAsync(UserDto user);
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<PagedResult<User>> GetPagedUsers(PaginationModel model);
        Task<User?> UpdateAsync(UpdateUserDto user);
    }
}