using atm_api.Data.Models;
using atm_api.DataTransferObjects;
using AutoMapper;

namespace atm_api.Mappers
{
    public class TransactionMapper : Profile
    {
        public TransactionMapper() 
        {
            CreateMap<Transaction, GetTransactionDto>();
            CreateMap<Transaction, CreateTransactionDto>();
            CreateMap<CreateTransactionDto, Transaction>();
        }
    }
}
