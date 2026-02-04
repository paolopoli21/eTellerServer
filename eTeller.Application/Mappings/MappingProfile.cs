using AutoMapper;
using eTeller.Application.Features.Accounts.Queries.GetAccounts;
using eTeller.Domain.Models;

namespace eTeller.Application.Mappings
{
    public class MappingProfile : Profile
    {
        protected MappingProfile()
        {
            CreateMap<Account, AccountVm>();
        }
    }
}
