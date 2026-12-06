using atm_api.Data.Models;
using atm_api.DataTransferObjects;
using atm_api.Services;
using atm_api.Validators;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace atm_api.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IAccountService _accountService;

        public AccountController(IMapper mapper, IAccountService accountService)
        {
            this._mapper = mapper;
            this._accountService = accountService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> ListAccounts()
        {
            List<Account> list = await this._accountService.ListAccounts().ToListAsync();

            ApiResponse response = new()
            {
                Data = list.Select(A => this._mapper.Map<Account, GetAccountDto>(A) )
            };
            
            return response;
        }

        [HttpGet("{id}/transactions")]
        public async Task<ActionResult<ApiResponse>> ListAccountTransactions(int id)
        {
            List<Transaction?> list = await this._accountService.ListAccountTransactions(id).ToListAsync();

            ApiResponse response = new()
            {
                Data = list.Select(t => this._mapper.Map<Transaction, GetTransactionDto>(t))
            };

            return response;
        }
    }
}