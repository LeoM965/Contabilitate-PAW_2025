using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace Contabilitate
{
    public class SqlTransactionRepository : ITransactionRepository
    {
        private readonly string _connectionString;
        private readonly IAccountRepository _accountRepository;

        public SqlTransactionRepository(string connectionString, IAccountRepository accountRepository)
        {
            _connectionString = connectionString;
            _accountRepository = accountRepository;
        }

        public List<Tranzactie> GetAll()
        {
            List<Tranzactie> transactions = new List<Tranzactie>();
            List<Cont> accounts = _accountRepository.GetAll();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Tranzactii", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Tranzactie t = new Tranzactie
                        {
                            CodTranzactie = (int)reader["codTranzactie"],
                            DataTranzactie = (DateTime)reader["dataTranzactie"],
                            Suma = (decimal)reader["suma"],
                            Descriere = (string)reader["descriere"],
                            TipTranzactie = (TipTranzactie)Enum.Parse(typeof(TipTranzactie), reader["tipTranzactie"].ToString()),
                            StatusTranzactie = (StatusTranzactie)Enum.Parse(typeof(StatusTranzactie), reader["statusTranzactie"].ToString()),
                            NumarDocument = reader["numarDocument"]?.ToString(),
                            Observatii = reader["observatii"]?.ToString()
                        };

                        int? codDebit = reader["codContDebit"] as int?;
                        int? codCredit = reader["codContCredit"] as int?;

                        if (codDebit.HasValue) t.ContDebit = accounts.FirstOrDefault(a => a.CodCont == codDebit.Value);
                        if (codCredit.HasValue) t.ContCredit = accounts.FirstOrDefault(a => a.CodCont == codCredit.Value);

                        transactions.Add(t);
                    }
                }
            }
            return transactions;
        }

        public Tranzactie GetById(int id)
        {
            return GetAll().FirstOrDefault(t => t.CodTranzactie == id);
        }

        public void Add(Tranzactie t)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand(@"INSERT INTO Tranzactii 
                            (codTranzactie, dataTranzactie, suma, descriere, codContDebit, codContCredit, tipTranzactie, statusTranzactie, numarDocument, observatii) 
                            VALUES (@cod, @data, @suma, @desc, @debit, @credit, @tip, @status, @doc, @obs)", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@cod", t.CodTranzactie);
                            cmd.Parameters.AddWithValue("@data", t.DataTranzactie);
                            cmd.Parameters.AddWithValue("@suma", t.Suma);
                            cmd.Parameters.AddWithValue("@desc", t.Descriere);
                            cmd.Parameters.AddWithValue("@debit", (object)t.ContDebit?.CodCont ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@credit", (object)t.ContCredit?.CodCont ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@tip", t.TipTranzactie.ToString());
                            cmd.Parameters.AddWithValue("@status", t.StatusTranzactie.ToString());
                            cmd.Parameters.AddWithValue("@doc", (object)t.NumarDocument ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@obs", (object)t.Observatii ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }



        public int GenerateNewTransactionCode()
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT ISNULL(MAX(codTranzactie), 0) + 1 FROM Tranzactii", conn))
            {
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
