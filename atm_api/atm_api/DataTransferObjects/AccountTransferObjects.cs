using atm_api.Data.Models;

namespace atm_api.DataTransferObjects
{
    public class GetAccountDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Balance { get; set; }

    }
}