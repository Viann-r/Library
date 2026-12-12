using ichi.Menu;
using ichi.Repositories;
using ichi.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Spectre.Console.Cli;

namespace ichi
{
    internal class Program
    {
        static void Main(string[] args)
        {


            string connectionString = "Server=(localdb)\\MSSQLLocalDB; Integrated Security=True; Database = library; TrustServerCertificate=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "Select * from mbooks";
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            int id = int.Parse(reader["id"].ToString());
                            string bName = reader["bName"].ToString();
                            int vol = int.Parse(reader["vol"].ToString());
                            string bDescription = reader["bDescription"].ToString();
                            decimal price = Convert.ToDecimal(reader["price"].ToString());
                            int stock = int.Parse(reader["stock"].ToString());
                        }
                    }
                } 
            }



                IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            UserRepository userRepository = new UserRepository();
            BookRepository bookRepository = new BookRepository();
            PurchaseRepository purchaseRepository = new PurchaseRepository();

            EmailService emailService = new EmailService(configuration);

            BookService bookService = new BookService(bookRepository);
            PurchaseService purchaseService = new PurchaseService(purchaseRepository);
            UserService userService = new UserService(userRepository, emailService);

            ClientMenu clientMenu = new ClientMenu(bookService, userService, purchaseService);


            AdminMenu adminMenu = new AdminMenu(bookService, userService, purchaseService);
            UserMenu userMenu = new UserMenu(configuration, userService, clientMenu, adminMenu);

           
            userMenu.ShowMainMenu();
        }
    }
}
