using System;
using System.Collections.Generic;

namespace Contabilitate
{
    public class AccountingService : IAccountingService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public AccountingService(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public void AddAccount(Cont cont)
        {
            _accountRepository.Add(cont);
        }

        public void UpdateAccount(Cont cont)
        {
            _accountRepository.Update(cont);
        }

        public void AddTransaction(Tranzactie tranzactie)
        {
            _transactionRepository.Add(tranzactie);
        }

        public List<Cont> GetAccounts() => _accountRepository.GetAll();

        public List<Tranzactie> GetTransactions() => _transactionRepository.GetAll();

        public int GetNextTransactionCode() => _transactionRepository.GenerateNewTransactionCode();
    }
}
