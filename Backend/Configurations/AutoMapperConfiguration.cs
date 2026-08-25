using AutoMapper;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Response;

namespace Retail_and_Wholesale.Configurations
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        {
            CreateMap<ApplicationUser, ApplicationUserResponseDto>();
        }
    }
}
