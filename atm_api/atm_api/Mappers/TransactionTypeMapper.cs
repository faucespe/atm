using atm_api.Data.Models;
using atm_api.DataTransferObjects;
using AutoMapper;

namespace atm_api.Mappers
{
    public class TransactionTypeMapper : Profile
    {
        public TransactionTypeMapper() 
        {
            CreateMap<TransactionType, GetTransactionTypeDto>();
        }
    }
}
