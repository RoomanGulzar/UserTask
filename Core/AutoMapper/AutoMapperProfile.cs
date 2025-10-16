using AutoMapper;
using Task.Core.DTO;
using Task.Data.Entities;

namespace Task.Core.AutoMapper
{
    public class AutoMapperProfile:Profile
    {

        public AutoMapperProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UpdateUserDto>().ReverseMap();
        }
    }
}
