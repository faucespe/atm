using atm_api.Data.Models;

namespace atm_api.DataTransferObjects
{
    public class GetTransactionDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public decimal Amount { get; set; }
        public int AccountId { get; set; }
        public int TransactionTypeId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public GetTransactionTypeDto TransactionType { get; set; } = null!;
    }

    public class CreateTransactionDto
    {
        public string? Description { get; set; }
        public int? AccountId { get; set; }
        public decimal? Amount { get; set; }
    }

    public class CreateTransactionTransferDto
    {
        public string? Description { get; set; }
        public int? FromAccountId { get; set; }
        public int? ToAccountId { get; set; }
        public decimal? Amount { get; set; }
    }
}