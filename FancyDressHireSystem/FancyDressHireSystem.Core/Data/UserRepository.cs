using System.Data;
using Microsoft.Data.SqlClient;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Core.Data
{
    ///<summary>
    ///Reads users from the Users table for login.
    ///</summary>
    public class UserRepository
    {
        private readonly DatabaseConnection _database;

        //SQL server error numbers (Ref: Microsoft learn, "Database engine events and errors")
        private const int DuplicateKeyError = 2627;  //UNIQUE/ PRIMARY KEY broken
        private const int DuplicateIndexError = 2601; //unique index broken
        private const int ConstraintError = 547; //CHECK rule broken

        ///<summary>
        ///Creates a user repository that users the shared database connection.
        ///</summary>

        public UserRepository(DatabaseConnection database)
        {
            _database = database;
        }

        ///<summary>
        ///find a user by login name
        ///</summary>
        ///<returns> The matching user or null if user not found.</returns>
        public async Task<User?> GetByUsernameAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return null;

            string sql = "SELECT UserId, UserName, PasswordHash,PasswordSalt,UserRole, CustomerId " +
                                    " FROM Users WHERE UserName = @UserName";
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@UserName", SqlDbType.NVarChar, 20).Value = userName.Trim();

                using SqlDataReader reader = await command.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                    return null;

                int customerIdColumn = reader.GetOrdinal("CustomerId");
                return new User(
                    reader.GetString(reader.GetOrdinal("UserId")),
                    reader.GetString(reader.GetOrdinal("UserName")),
                    reader.GetString(reader.GetOrdinal("PasswordHash")),
                    reader.GetString(reader.GetOrdinal("PasswordSalt")),
                    reader.GetString(reader.GetOrdinal("UserRole")),
                    reader.IsDBNull(customerIdColumn) ? null : reader.GetString(customerIdColumn));
            }

            catch (SqlException)
            {
                throw new InvalidOperationException("Database not available");
            }
        }

        ///<summary>
        ///Registers a new customer: creates the customer record and login together
        ///Both inserts run in one transaction, so either both are saved or neither is saved
        ///</summary>
        ///<param name="fullName">The customer's full name</param>
        ///<param name="email">The customer's email</param>
        ///<param name="phone">The customer's phone number</param>
        ///<param name="userName">The login name they chose (3-20 characters, must be free).</param>
        /// <param name="passwordHash">The password already hashed with PasswordHasher.</param>
        /// <param name="passwordSalt">The salt used for that hash.</param>
        /// <returns>The new Customer (with its new ID, e.g. "C011").</returns>
        public async Task<Customer> RegisterCustomerAsync(string fullName, string email, string phone, string userName, string passwordHash, string passwordSalt)
        {
            using SqlConnection connection = await _database.GetConnectionAsync();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                //name customer ID eg C011
                string customerId = "C" + (await GetHighestNumberAsync(connection, transaction,
                    "SELECT ISNULL(MAX(CAST(SUBSTRING(CustomerId, 2, 10) AS INT)), 0) FROM Customers;") + 1).ToString("D3");
                //build the customer: the customer class checks name, email and phone
                Customer customer = new Customer(customerId, fullName, email, phone);

                using SqlCommand customerCommand = new SqlCommand(
                    "INSERT INTO Customers (CustomerId, FullName, Email, Phone) " + "VALUES (@CustomerId, @FullName, @Email, @Phone);", connection, transaction);
                customerCommand.Parameters.Add("@CustomerId", SqlDbType.NVarChar, 10).Value = customer.CustomerId;
                customerCommand.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = customer.FullName;
                customerCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = customer.Email;
                customerCommand.Parameters.Add("@Phone", SqlDbType.NVarChar, 15).Value = customer.Phone;
                await customerCommand.ExecuteNonQueryAsync();

                //next user ID eg U003 then the login linked to the customer
                string userId = "U" + (await GetHighestNumberAsync(connection, transaction,
                    "SELECT ISNULL(MAX(CAST(SUBSTRING(UserId, 2, 10) AS INT)), 0) FROM Users;") + 1).ToString("D3");
                using SqlCommand userCommand = new SqlCommand(
                    "INSERT INTO Users (UserId, UserName, PasswordHash, PasswordSalt, UserRole, CustomerId) " + "VALUES (@UserId, @UserName, @PasswordHash, @PasswordSalt, N'Customer', @CustomerId);", connection, transaction);
                userCommand.Parameters.Add("@UserId", SqlDbType.NVarChar, 10).Value = userId;
                userCommand.Parameters.Add("@UserName", SqlDbType.NVarChar, 20).Value = userName.Trim();
                userCommand.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = passwordHash;
                userCommand.Parameters.Add("@PasswordSalt", SqlDbType.NVarChar, 64).Value = passwordSalt;
                userCommand.Parameters.Add("@CustomerId", SqlDbType.NVarChar, 10).Value = customer.CustomerId;
                await userCommand.ExecuteNonQueryAsync();

                //both worked,save them together
                await transaction.CommitAsync();
                return customer;

            }
            catch (ArgumentException)
            {
                //bad name/email/phone from  the Customer class: undo, pass the message on 
                await transaction.RollbackAsync();
                throw;
            }
            catch (SqlException ex) when (ex.Number == DuplicateKeyError || ex.Number == DuplicateIndexError)
            {
                await transaction.RollbackAsync();
                throw new ArgumentException("That username is already taken");

            }
            catch (SqlException ex) when (ex.Number == ConstraintError)
            {
                await transaction.RollbackAsync();
                throw new ArgumentException("Username must be 3 to 20 characters");

            }
            catch (SqlException)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException("Database is not available");

            }

        }
        /// <summary>
        /// Runs a "highest ID number" query inside the current transaction.
        /// </summary>
        private static async Task<int> GetHighestNumberAsync(SqlConnection connection, SqlTransaction transaction, string sql)
        {
            using SqlCommand command = new SqlCommand(sql, connection, transaction);
            return (int)(await command.ExecuteScalarAsync() ?? 0);
        }
    }
}