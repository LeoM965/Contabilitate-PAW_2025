using System;
using System.Collections.Generic;

namespace Contabilitate
{
    public interface IRepository<T>
    {
        List<T> GetAll();
        T GetById(int id);
        void Add(T item);
    }

    public interface IAccountRepository : IRepository<Cont> 
    {
        void Update(Cont item);
    }

    public interface ITransactionRepository : IRepository<Tranzactie>
    {
        int GenerateNewTransactionCode();
    }

    public interface IDataService
    {
        void Export(string path, Tranzactie tranzactie);
        List<Tranzactie> Import(string path);
    }

    public interface IAccountingService
    {
        void AddAccount(Cont cont);
        void UpdateAccount(Cont cont);
        void AddTransaction(Tranzactie tranzactie);
        List<Cont> GetAccounts();
        List<Tranzactie> GetTransactions();
        int GetNextTransactionCode();
    }
}
