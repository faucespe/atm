using atm_api.Data.Enums;
using atm_api.DataTransferObjects;

namespace atm_api.Validators
{
    public interface ITransactionValidator
    {   
        bool ValidateCreateTransaction(int? id, CreateTransactionDto data, List<string> messages, TransactionTypeEnum transactionType);
        bool ValidateCreateTransactionTransfer(int? id, CreateTransactionTransferDto data, List<string> messages);
    }
}
