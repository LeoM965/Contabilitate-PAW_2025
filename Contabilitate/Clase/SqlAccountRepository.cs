using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Contabilitate
{
    public class SqlAccountRepository : IAccountRepository
    {
        private readonly string _connectionString;

        public SqlAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Cont> GetAll()
        {
            List<Cont> accounts = new List<Cont>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Conturi", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        accounts.Add(new Cont(
                            (int)reader["codCont"],
                            (string)reader["denumireCont"],
                            (decimal)reader["soldInitial"],
                            (TipCont)Enum.Parse(typeof(TipCont), reader["tipCont"].ToString())
                        ));
                    }
                }
            }
            return accounts;
        }

        public Cont GetById(int id)
        {
            return GetAll().FirstOrDefault(c => c.CodCont == id);
        }

        public void Add(Cont cont)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("INSERT INTO Conturi (codCont, denumireCont, soldInitial, tipCont) VALUES (@cod, @nume, @sold, @tip)", conn))
            {
                cmd.Parameters.AddWithValue("@cod", cont.CodCont);
                cmd.Parameters.AddWithValue("@nume", cont.DenumireCont);
                cmd.Parameters.AddWithValue("@sold", cont.SoldInitial);
                cmd.Parameters.AddWithValue("@tip", cont.TipCont.ToString());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Cont cont)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("UPDATE Conturi SET denumireCont = @nume, soldInitial = @sold, tipCont = @tip WHERE codCont = @cod", conn))
            {
                cmd.Parameters.AddWithValue("@cod", cont.CodCont);
                cmd.Parameters.AddWithValue("@nume", cont.DenumireCont);
                cmd.Parameters.AddWithValue("@sold", cont.SoldInitial);
                cmd.Parameters.AddWithValue("@tip", cont.TipCont.ToString());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


    }
}
