using atm_api.Data.Models;
using atm_api.Data.Enums;
using static atm_api.Services.TransactionService;

namespace atm_api.Services
{
    public interface ITransactionService
    {
        Task CreateTransaction(Transaction transaction, TransactionTypeEnum transactionType);
        Task CreateTransactionTransfer(Transaction senderTransaction, Transaction receiverTransaction);
    }
}
