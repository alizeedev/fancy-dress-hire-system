using System.Data;
using Microsoft.Data.SqlClient;
using FancyDressHireSystem.Core.Models;


namespace FancyDressHireSystem.Core.Data
{

    ///<summary>
    ///Reads and saves rentals in the Rentals table</summary>
    public class RentalRepository
    {
        //SQL server error numbers(ref:Microsoft Learn,"Database engine events and errors")
        private const int DuplicateKeyError = 2627;
        private const int ConstraintError = 547;
        private const string RentalColumns = "RentalId, CostumeId,CustomerId,StartDate, DueDate,ReturnDate,TotalCost,LateFee,LateFeePaid";

        private readonly DatabaseConnection _database;
        /// <summary>
        /// Creates a rental repository that uses the shared databse connection.
        /// </summary>
        public RentalRepository(DatabaseConnection database)
        {
            _database = database;
        }

        ///<summary>
        ///Gets every rental,returned or not, newest first
        ///</summary>
        ///<returns>An array of all results</returns>
        public async Task<Rental[]> GetAllAsync()
        {
            return await QueryRentalAsync("", "ORDER BY StartDate DESC, RentalId DESC", int.MaxValue);
        }

        ///<summary>
        ///Gets every rental that has not been returned yet, including overdue ones</summary>
        ///<returns>An array of active rentals, soonest due first.</returns>
        public async Task<Rental[]> GetActiveAsync()
        {
            return await QueryRentalAsync("WHERE ReturnDate IS NULL", "ORDER BY DueDate", int.MaxValue);

        }

        ///<summary>
        ///Gets every rental that is overdue</summary>
        ///<returns>An array of overdue rentals, most overdue first.</returns>
        public async Task<Rental[]> GetOverdueAsync()
        {
            return await QueryRentalAsync("WHERE ReturnDate IS NULL AND DueDate <CAST(GETDATE() AS DATE)", "ORDER BY DueDate", int.MaxValue);

        }

        ///<summary>
        ///Gets the most recent rentals
        ///</summary>
        ///<param name="count">How many rentals to return</param>
        ///<returns>An array of up to <paramref name="count"/> rentals,newest first</returns>
        public async Task<Rental[]> GetRecentAsync(int count)
        {
            if (count <= 0)
                return new Rental[0];
            return await QueryRentalAsync("", "ORDER BY StartDate DESC, RentalId DESC", count);
        }

        ///<summary>
        ///saves a new rental</summary>
        ///<param name="rental">rental to save</param>
        public async Task InsertAsync(Rental rental)
        {
            string sql = "INSERT INTO Rentals(" + RentalColumns + ")" +
                "VALUES (@RentalId,@CostumeId,@CustomerId,@StartDate,@DueDate,@ReturnDate,@TotalCost,@LateFee,@LateFeePaid);";
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@RentalId", SqlDbType.NVarChar, 10).Value = rental.RentalId;
                command.Parameters.Add("@CostumeId", SqlDbType.NVarChar, 10).Value = rental.CostumeId;
                command.Parameters.Add("@CustomerId", SqlDbType.NVarChar, 10).Value = rental.CustomerId;
                command.Parameters.Add("@StartDate", SqlDbType.Date).Value = rental.StartDate;
                command.Parameters.Add("@DueDate", SqlDbType.Date).Value = rental.DueDate;

                // a missing return date is stored as NULL
                command.Parameters.Add("@ReturnDate", SqlDbType.Date).Value = (object?)rental.ReturnDate ?? DBNull.Value;
                AddMoneyParameter(command, "@TotalCost", rental.TotalCost);
                AddMoneyParameter(command, "@LateFee", rental.LateFee);
                command.Parameters.Add("@LateFeePaid", SqlDbType.Bit).Value = rental.LateFeePaid;

                await command.ExecuteNonQueryAsync();

            }

            catch (SqlException ex) when (ex.Number == DuplicateKeyError)
            {
                throw new ArgumentException($"A rental with ID {rental.RentalId} already exists.");
            }

            catch (SqlException ex) when (ex.Number == ConstraintError)
            {
                throw new ArgumentException("The costume or the customer doesnt exist or dates are not valid.");

            }

            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available");
            }

        }

        ///<summary>
        ///Marks a rental as returned.Only works on rentals that are not returned
        ///</summary>
        ///<param name="rentalId">The ID  of the rental</param>
        ///<param name="returnDate">The date the costume came back</param>
        ///<param name="lateFee">Late fee owed (0 if returned on time).</param>
        ///<returns>True if the updated,false if the ID is not found or it was already returned</returns>
        public async Task<bool> MarkReturnedAsync(string rentalId, DateTime returnDate, decimal lateFee = 0)
        {
            string sql = "UPDATE Rentals SET ReturnDate = @ReturnDate, LateFee = @LateFee " + " WHERE RentalId=@RentalId AND ReturnDate IS NULL;";
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@RentalId", SqlDbType.NVarChar, 10).Value = rentalId;
                command.Parameters.Add("@ReturnDate", SqlDbType.Date).Value = returnDate;
                AddMoneyParameter(command, "@LateFee", lateFee);

                int rowsChanged = await command.ExecuteNonQueryAsync();
                return rowsChanged > 0;
            }
            catch (SqlException ex) when (ex.Number == ConstraintError)
            {
                throw new ArgumentException("Return date cannot be before the start date.");

            }
            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available");
            }
        }
      
        ///<summary>
        ///Runs a rental query and returns the rows as an array
        ///The command runs 2 queries: first one counts the rows and second one reads them.
        ///</summary>
        private async Task<Rental[]> QueryRentalAsync(string whereClause, string orderBy, int maxRows)
        {
            string sql = "SELECT COUNT(*) FROM Rentals " + whereClause + ";" + "SELECT TOP (@MaxRows)" + RentalColumns + " FROM Rentals " + whereClause + " " + orderBy + ";";
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@MaxRows", SqlDbType.Int).Value = maxRows;
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                //1st result: how many rows match, to know array size

                await reader.ReadAsync();
                int count = Math.Min(reader.GetInt32(0), maxRows);
                Rental[] rentals = new Rental[count];

                //2nd results:the rows themselves

                await reader.NextResultAsync();
                int index = 0;
                while (index < count && await reader.ReadAsync())
                {
                    rentals[index] = ReadRental(reader);
                    index++;
                }
                return rentals;
            }
            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available.");
            }
        }

        ///<summary>
        ///Finds one rental by its ID</summary>
        ///<returns>The rental  or null if not found</returns>
        public async Task<Rental?> GetByIdAsync(string rentalId)
        {
            string sql = "SELECT " + RentalColumns + " FROM Rentals WHERE RentalId = @RentalId;";

            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@RentalId", SqlDbType.NVarChar, 10).Value = rentalId;

                using SqlDataReader reader = await command.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                    return null;
                return ReadRental(reader);
            }

            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available");
            }

        }

        ///<summary>
        ///Returns a rental: sets the return date and late fee and puts the costume back in stock.
        ///Both updates run in one transaction so either both are saved or neither is saved.
        ///</summary>
        ///<returns>True if returned and false if rental wasnt found or if it was already returned.</returns>
        public async Task<bool> ReturnRentalAsync(string rentalId, string costumeId, DateTime returnDate, decimal lateFee)
        {
            string updateRental = "Update Rentals SET ReturnDate = @ReturnDate, LateFee = @LateFee " + "WHERE RentalId = @RentalId AND ReturnDate IS NULL;";
            string updateStock = "UPDATE Costumes SET AvailableQuantity = AvailableQuantity + 1 " + "WHERE CostumeId = @CostumeId AND AvailableQuantity < TotalQuantity;";

            using SqlConnection connection = await _database.GetConnectionAsync();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                //Mark the rental as returned
                using SqlCommand rentalCommand = new SqlCommand(updateRental, connection, transaction);
                rentalCommand.Parameters.Add("@RentalId", SqlDbType.NVarChar, 10).Value = rentalId;
                rentalCommand.Parameters.Add("@ReturnDate", SqlDbType.Date).Value = returnDate;
                AddMoneyParameter(rentalCommand, "@LateFee", lateFee);

                int rowsChanged = await rentalCommand.ExecuteNonQueryAsync();
                if (rowsChanged == 0)
                {
                    // not found or already returned: undo and stop
                    await transaction.RollbackAsync();
                    return false;
                }

                // put one unit of the costume back in stock
                using SqlCommand stockCommand = new SqlCommand(updateStock, connection, transaction);
                stockCommand.Parameters.Add("@CostumeId", SqlDbType.NVarChar, 10).Value = costumeId;
                await stockCommand.ExecuteNonQueryAsync();

                //both worked: save them together
                await transaction.CommitAsync();
                return true;
            }
            catch (SqlException)
            {
                //if anything failed, undo both changes
                await transaction.RollbackAsync();
                throw new InvalidOperationException("Database is not available");
            }
        }

        ///<summary>
        ///Works out the next rental ID , eg  "R016"  if "R015" is the highest.</summary>
        ///<returns>The next free rental ID.</returns>
        public async Task<string> GetNextIdAsync()
        {
            //take the number part of every ID (eg. 15 for R015) and find the biggest
            string sql = "SELECT ISNULL(MAX(CAST(SUBSTRING(RentalId, 2, 10) AS INT)), 0) FROM Rentals;";

            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                using SqlCommand command = new SqlCommand(sql, connection);
                int highest = (int)(await command.ExecuteScalarAsync() ?? 0);
                return "R" + (highest + 1).ToString("D3"); //D3 means at least 3 digits so 16 -> 016
            }

            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available");

            }

        }

        ///<summary>
        ///Hires a costume: takes one unit out of the stock and saves the new rental
        ///Both run in one transaction so either both are saved or neither is.
        ///</summary>
        ///<returns>True is hired and false if no units are available for hire.</returns>
        public async Task<bool> HireRentalAsync(Rental rental)
        {
            string updateStock = "UPDATE Costumes SET AvailableQuantity = AvailableQuantity - 1 " + "WHERE CostumeId =@CostumeId AND AvailableQuantity > 0;";
            string insertRental = "INSERT INTO Rentals (" + RentalColumns + ") " + "VALUES (@RentalId, @CostumeId,@CustomerId,@StartDate,@DueDate, " + "NULL, @TotalCost, 0, 0);";

            using SqlConnection connection = await _database.GetConnectionAsync();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                //take one unit out of the stock if at least one is available
                using SqlCommand stockCommand = new SqlCommand(updateStock, connection, transaction);
                stockCommand.Parameters.Add("@CostumeId", SqlDbType.NVarChar, 10).Value = rental.CostumeId;
                int rowsChanged = await stockCommand.ExecuteNonQueryAsync();
                if (rowsChanged == 0)
                {
                    //no units available
                    await transaction.RollbackAsync();
                    return false;
                }

                //save the new rental
                using SqlCommand rentalCommand = new SqlCommand(insertRental, connection, transaction);
                rentalCommand.Parameters.Add("@RentalId", SqlDbType.NVarChar, 10).Value = rental.RentalId;
                rentalCommand.Parameters.Add("@CostumeId", SqlDbType.NVarChar, 10).Value = rental.CostumeId;
                rentalCommand.Parameters.Add("@CustomerId", SqlDbType.NVarChar, 10).Value = rental.CustomerId;
                rentalCommand.Parameters.Add("@StartDate", SqlDbType.Date).Value = rental.StartDate;
                rentalCommand.Parameters.Add("@DueDate", SqlDbType.Date).Value = rental.DueDate;
                AddMoneyParameter(rentalCommand, "@TotalCost", rental.TotalCost);
                await rentalCommand.ExecuteNonQueryAsync();

                //both worked:save them together
                await transaction.CommitAsync();
                return true;
            }
            catch (SqlException)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException("Database is not available");
            }
        }

        ///<summary>
        ///Gets every rental (past and current) for one customer, newest first
        ///</summary>
        ///<param name="customerId">The customer eg "C001". </param>
        ///<returns>An array of the customer's rentals</returns>
        public async Task<Rental[]> GetByCustomerAsync(string customerId)
        {
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                //Count this customer's rentals so we know the array size
                using SqlCommand countCommand = new SqlCommand(
                    "SELECT COUNT(*) FROM Rentals WHERE CustomerId = @CustomerId;", connection);
                countCommand.Parameters.Add("@CustomerId", SqlDbType.NVarChar, 10).Value = customerId;
                int count = (int)(await countCommand.ExecuteScalarAsync() ?? 0);
                Rental[] rentals = new Rental[count];

                //read them into the array
                using SqlCommand command = new SqlCommand(
                    "SELECT " + RentalColumns + " FROM Rentals WHERE CustomerId = @CustomerId " +
                    "ORDER BY StartDate DESC, RentalId DESC;", connection);
                command.Parameters.Add("@CustomerId", SqlDbType.NVarChar, 10).Value = customerId;
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                int index = 0;
                while (index < count && await reader.ReadAsync())
                {
                    rentals[index] = ReadRental(reader);
                    index++;
                }
                return rentals;

            }
            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available");
            }
        }

        ///<summary>
        ///Turns the current database row into a Rental object.
        ///</summary>
        private static Rental ReadRental(SqlDataReader reader)
        {
            int returnDateColumn = reader.GetOrdinal("ReturnDate");
            DateTime? returnDate = reader.IsDBNull(returnDateColumn)
                ? null
                : reader.GetDateTime(returnDateColumn);
            return new Rental(
                reader.GetString(reader.GetOrdinal("RentalId")),
                reader.GetString(reader.GetOrdinal("CostumeId")),
                reader.GetString(reader.GetOrdinal("CustomerId")),
                reader.GetDateTime(reader.GetOrdinal("StartDate")),
                reader.GetDateTime(reader.GetOrdinal("DueDate")),
                returnDate,
                reader.GetDecimal(reader.GetOrdinal("TotalCost")),
                reader.GetDecimal(reader.GetOrdinal("LateFee")),
                reader.GetBoolean(reader.GetOrdinal("LateFeePaid"))
            );
        }

        ///<summary>
        ///Adds a money value as a Decimal(8,2) parameter</summary>
        private static void AddMoneyParameter(SqlCommand command,string name,decimal value)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = 8;
            parameter.Scale = 2;
            parameter.Value = value;
        }
                
    }   

}

    