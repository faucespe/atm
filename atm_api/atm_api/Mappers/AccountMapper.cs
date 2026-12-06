using atm_api.Data.Models;
using atm_api.DataTransferObjects;
using AutoMapper;

namespace atm_api.Mappers
{
    public class AccountMapper : Profile
    {
        public AccountMapper() 
        {
            CreateMap<Account, GetAccountDto>();
        }
    }
}
