using Task.Core.Helpers.Pagination;
using Task.Core.Repository;
using Task.Data.Entities;

namespace Task.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _user;

        public UserService(IUserRepository user)
        {
            _user = user;
        }

        public Task<User?> AddAsync(User user)
        {
            return _user.AddAsync(user);
        }

        public Task<List<User>> GetAllAsync()
        {
            return _user.GetAllAsync();
        }

        public Task<User?> GetByIdAsync(Guid id)
        {
            return _user.GetByIdAsync(id);
        }

        public Task<User?> UpdateAsync(User user)
        {
            return _user.UpdateAsync(user);
        }


        public async Task<PagedResult<User>> GetPagedUsers(PaginationModel model)
        {
            var res = await _user.GetPagedUsersAsync(model.PageNumber, model.PageSize, model.Search);
            return new()
            {
                Items = res.Users,
                PageNumber = model.PageNumber,
                PageSize = model.PageSize,
                TotalCount = res.TotalCount
            };
        }
    }
}
