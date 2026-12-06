using atm_api.Data;
using atm_api.Data.Enums;
using atm_api.DataTransferObjects;

namespace atm_api.Validators
{
    public class TransactionValidator : ITransactionValidator
    {
        private readonly AtmDb _Database;

        public TransactionValidator(AtmDb database)
        {
            this._Database = database;
        }

        public bool ValidateCreateTransaction(int? id, CreateTransactionDto data, List<string> messages, TransactionTypeEnum transactionType)
        {
            List<string> innerMessages = new();

            //Description
            if (string.IsNullOrWhiteSpace(data.Description))
            { 
                innerMessages.Add("Description is required.");
            }
            else if (data.Description.Trim().Length > 50)
            {
                innerMessages.Add("Description must be less than or equal to 50 characters.");
            }

            // Amount
            if (!data.Amount.HasValue)
            {
                innerMessages.Add("Amount is required.");
            }
            else if (data.Amount.Value <= 0)
            {
                innerMessages.Add("Amount must be greater than 0.");
            }

            // AccountId
            if (!data.AccountId.HasValue)
            {
                innerMessages.Add("AccountId is required.");
            }
            else if (data.AccountId.Value <= 0)
            {
                innerMessages.Add("AccountId must be a valid id.");
            }
            else if (!this._Database.Account.Any(a => a.Id == data.AccountId.Value))
            {
                innerMessages.Add("Account does not exist, you need to select a valid account.");
            }
            else if (transactionType == TransactionTypeEnum.Withdraw
                     && this._Database.Account.Any(a => a.Id == data.AccountId.Value && a.Balance < data.Amount))
            {
                innerMessages.Add("Insufficient funds, the account does not have enough balance to complete the withdrawal.");
            }

            messages.AddRange(innerMessages);

            return !innerMessages.Any();
        }

        public bool ValidateCreateTransactionTransfer(int? id, CreateTransactionTransferDto data, List<string> messages)
        {
            List<string> innerMessages = new();

            //Description
            if (string.IsNullOrWhiteSpace(data.Description))
            {
                innerMessages.Add("Description is required.");
            }
            else if (data.Description.Trim().Length > 50)
            {
                innerMessages.Add("Description must be less than or equal to 50 characters.");
            }

            // Amount
            if (!data.Amount.HasValue)
            {
                innerMessages.Add("Amount is required.");
            }
            else if (data.Amount.Value <= 0)
            {
                innerMessages.Add("Amount must be greater than 0.");
            }

            // FromAccountId
            if (!data.FromAccountId.HasValue)
            {
                innerMessages.Add("FromAccountId is required.");
            }
            else if (data.FromAccountId.Value <= 0)
            {
                innerMessages.Add("FromAccountId must be a valid id.");
            }
            else if (!this._Database.Account.Any(a => a.Id == data.FromAccountId.Value))
            {
                innerMessages.Add("Account does not exist, you need to select a valid account to send money.");
            }
            else if (this._Database.Account.Any(a => a.Id == data.FromAccountId.Value && a.Balance < data.Amount))
            {
                innerMessages.Add("Insufficient funds, the sender account does not have enough balance to complete the transfer.");
            }

            // ToAccountId
            if (!data.ToAccountId.HasValue)
            {
                innerMessages.Add("ToAccountId is required.");
            }
            else if (data.ToAccountId.Value <= 0)
            {
                innerMessages.Add("ToAccountId must be a valid id.");
            }
            else if (data.ToAccountId == data.FromAccountId)
            {
                innerMessages.Add("Sender and receiver accounts must be different.");
            }
            else if (!this._Database.Account.Any(a => a.Id == data.ToAccountId.Value))
            {
                innerMessages.Add("Account does not exist, you need to select a valid account to receive money.");
            }

            messages.AddRange(innerMessages);

            return !innerMessages.Any();
        }
    }
}