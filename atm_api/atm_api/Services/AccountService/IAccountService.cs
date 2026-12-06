using atm_api.Data.Models;

namespace atm_api.Services
{
    public interface IAccountService
    {
        IQueryable<Account> ListAccounts();
        IQueryable<Transaction?> ListAccountTransactions(int id);
    }
}
