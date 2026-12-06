using atm_api.Data.Models;

namespace atm_api.DataTransferObjects
{
    public class GetTransactionTypeDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = null!;

    }
}