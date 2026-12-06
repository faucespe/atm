using atm_api.Data;
using atm_api.Data.Models;
using atm_api.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace atm_api.Services
{
    public class TransactionService : ITransactionService
    { 
        private readonly AtmDb _database;
        public TransactionService(AtmDb database)
        {
            this._database = database;
        }

        private async Task AddTransaction(Transaction transaction, TransactionTypeEnum transactionType, bool isNegative = false)
        {
            transaction.Account = await _database.Account.FindAsync(transaction.AccountId)
                ?? throw new InvalidOperationException("Account not found.");

            if (isNegative)
            {
                transaction.Amount = -transaction.Amount;
            }

            transaction.TransactionTypeId = (int)transactionType;
            transaction.CreatedAt = DateTime.UtcNow;
            transaction.Account.Balance += transaction.Amount;

            this._database.Transaction.Add(transaction);
            await this._database.Entry(transaction).Reference(t => t.TransactionType).LoadAsync();
        }

        public async Task CreateTransaction(Transaction transaction, TransactionTypeEnum transactionType)
        {
            await AddTransaction(transaction, transactionType, transactionType == TransactionTypeEnum.Withdraw);
            await this._database.SaveChangesAsync();
        }

        public async Task CreateTransactionTransfer(Transaction senderTransaction, Transaction receiverTransaction)
        {
            await AddTransaction(senderTransaction, TransactionTypeEnum.Transfer, true);
            await AddTransaction(receiverTransaction, TransactionTypeEnum.Transfer);
            await this._database.SaveChangesAsync();
        }
    }
}
