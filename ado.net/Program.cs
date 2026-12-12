using Microsoft.Data.SqlClient;

namespace ado.net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=(localdb)\\MSSQLLocalDB; Integrated Security=True; Database = library; TrustServerCertificate=False";
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                //connection.Open();

                //string query = "Select * from mbooks";
                //using (SqlCommand command = new SqlCommand(query, connection))
                //{
                //    using (SqlDataReader reader = command.ExecuteReader())
                //    {
                //        while (reader.Read())
                //        {
                //            int id = int.Parse(reader["id"].ToString());
                //            string bName = reader["bName"].ToString();
                //            int vol = int.Parse(reader["vol"].ToString());
                //            string bDescription = reader["bDescription"].ToString();
                //            decimal price = Convert.ToDecimal(reader["price"].ToString());
                //            int stock = int.Parse(reader["stock"].ToString());
                //            Console.WriteLine($"{id}, {bName}, {vol}, {bDescription}, {price}, {stock}");
                //        }
                //    }
                //}



                string bookName = Console.ReadLine();
                decimal price = decimal.Parse(Console.ReadLine());
                int quantity = int.Parse(Console.ReadLine());
                string productCode = Console.ReadLine();
                int catId = int.Parse(Console.ReadLine());

                connection.Open();
                string query = "insert command write, doll";
                using(SqlCommand command = new SqlCommand(query,connection))
                {
                    command.ExecuteNonQuery();
                }

            }


        }
    }
}
