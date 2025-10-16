using AutoMapper;
using Task.Core.DTO;
using Task.Core.Helpers.Pagination;
using Task.Core.Repository;
using Task.Data.Entities;

namespace Task.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _user;
        private readonly IMapper _mapper;
        public UserService(IUserRepository user, IMapper mapper)
        {
            _user = user;
            _mapper = mapper;
        }

        public async Task<User?> AddAsync(UserDto model)
        {
            return await _user.AddAsync(_mapper.Map<User>(model));
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _user.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _user.GetByIdAsync(id);
        }

        public async Task<User?> UpdateAsync(UpdateUserDto model)
        {
            var existingUser = await _user.GetByIdAsync(model.Id);
            if (existingUser == null)
                return null;

            _mapper.Map(model, existingUser);
            return await _user.UpdateAsync(existingUser);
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
