using atm_api.Data;
using atm_api.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace atm_api.Services
{
    public class AccountService : IAccountService
    { 
        private readonly AtmDb _database;
        public AccountService(AtmDb database)
        {
            this._database = database;
        }

        public IQueryable<Account> ListAccounts()
        {
            return this._database.Account;
        }

        public IQueryable<Transaction> ListAccountTransactions(int id)
        {
            return this._database.Transaction.Include(t => t.TransactionType).Where(t => t.AccountId == id);
        }
    }
}
