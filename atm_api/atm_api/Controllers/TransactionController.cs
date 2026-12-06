using atm_api.Data.Models;
using atm_api.Data.Enums;
using atm_api.DataTransferObjects;
using atm_api.Services;
using atm_api.Validators;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace atm_api.Controllers
{
    [Route("api/transactions")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ITransactionService _transactionService;
        private readonly ITransactionValidator _transactionValidator;

        public TransactionController(IMapper mapper, ITransactionService transactionService, ITransactionValidator transactionValidator)
        {
            this._mapper = mapper;
            this._transactionService = transactionService;
            this._transactionValidator = transactionValidator;
        }

        [HttpPost("deposit")]
        public async Task<ActionResult<ApiResponse>> CreateTransactionDeposit(CreateTransactionDto data)
        {
            ApiResponse response = new();
            response.Success = this._transactionValidator.ValidateCreateTransaction(null, data, response.Messages, TransactionTypeEnum.Deposit);

            if (response.Success)
            {
                Transaction transaction = this._mapper.Map<CreateTransactionDto, Transaction>(data);
                await this._transactionService.CreateTransaction(transaction, TransactionTypeEnum.Deposit);
                response.Data = this._mapper.Map<Transaction, CreateTransactionDto>(transaction);
                response.Messages.Add("Transaction was created successfully");
            }

            return response;
        }

        [HttpPost("withdraw")]
        public async Task<ActionResult<ApiResponse>> CreateTransactionWithdraw(CreateTransactionDto data)
        {
            ApiResponse response = new();
            response.Success = this._transactionValidator.ValidateCreateTransaction(null, data, response.Messages, TransactionTypeEnum.Withdraw);

            if (response.Success)
            {
                Transaction transaction = this._mapper.Map<CreateTransactionDto, Transaction>(data);
                await this._transactionService.CreateTransaction(transaction, TransactionTypeEnum.Withdraw);
                response.Data = this._mapper.Map<Transaction, CreateTransactionDto>(transaction);
                response.Messages.Add("Transaction was created successfully");
            }

            return response;
        }

        [HttpPost("transfer")]
        public async Task<ActionResult<ApiResponse>> CreateTransactionTransfer(CreateTransactionTransferDto data)
        {
            ApiResponse response = new();
            response.Success = this._transactionValidator.ValidateCreateTransactionTransfer(null, data, response.Messages);

            if (response.Success)
            {
                Transaction senderTransaction = new()
                {
                    Description = data.Description,
                    Amount = (decimal)data.Amount,
                    AccountId = (int)data.FromAccountId,
                };

                Transaction receiverTransaction = new()
                {
                    Description = data.Description,
                    Amount = (decimal)data.Amount,
                    AccountId = (int)data.ToAccountId,
                };


                await this._transactionService.CreateTransactionTransfer(senderTransaction, receiverTransaction);

                response.Data = new
                {
                    Outgoing = _mapper.Map<GetTransactionDto>(senderTransaction),
                    Incoming = _mapper.Map<GetTransactionDto>(receiverTransaction)
                };

                response.Messages.Add("Transaction was created successfully");
            }

            return response;
        }
    }
}