using NewBankMvc.Models;
using Microsoft.Data.SqlClient;

namespace NewBankMvc.Repository
{
    public class AccountRepository
    {
        private readonly string cs;

        public AccountRepository(IConfiguration configuration)
        {
            cs = configuration.GetConnectionString("DBCS")!;
        }

        public void Save(Account account)
        {
            using SqlConnection con = new SqlConnection(cs);

            string query = "INSERT into Account (AccNo, Name, Balance) VALUES (@AccNo, @Name, @Balance)";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@AccNo", account.AccNo);
            cmd.Parameters.AddWithValue("@Name", account.Name);
            cmd.Parameters.AddWithValue("@Balance", account.Balance);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
