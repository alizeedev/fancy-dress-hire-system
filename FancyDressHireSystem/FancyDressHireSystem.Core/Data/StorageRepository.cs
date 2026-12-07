using Microsoft.Data.SqlClient;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Core.Data
{
    ///<summary>
    ///Reads the storeroom map for the shortest route feature.
    ///</summary>
    public class StorageRepository
    {
        private readonly DatabaseConnection _database;

        ///<summary>
        ///Creates a StorageRepository that uses the shared database connection.
        ///</summary>
        public StorageRepository(DatabaseConnection database)
        {
            _database = database;

        }

        ///<summary>
        ///Gets every place in the storeroom
        ///</summary>
        ///<returns>An array of all storeroom places, ordered by ID.</returns>
        public async Task<StorageNode[]> GetNodesAsync()
        {
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                //count the rows so we know how big the array must be
                using SqlCommand countCommand = new SqlCommand("SELECT COUNT(*) FROM StorageNode;", connection);
                int count = (int)(await countCommand.ExecuteScalarAsync() ?? 0);
                StorageNode[] nodes = new StorageNode[count];

                //read each row into the array
                using SqlCommand command = new SqlCommand(
                    "SELECT NodeId, Name FROM StorageNode ORDER BY NodeId;", connection);
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                int index = 0;
                while (index < count && await reader.ReadAsync())
                {
                    nodes[index] = new StorageNode(
                        reader.GetString(reader.GetOrdinal("NodeId")),
                        reader.GetString(reader.GetOrdinal("Name")));
                    index++;

                }

                return nodes;
            }
            catch(SqlException)
            {
                throw new InvalidOperationException("Database is not available");

            }
        }

        ///<summary>
        ///Gets every path between storeroom places.Each path is stored once;
        ///the route code treats it as going both ways
        ///</summary>
        ///<returns>An array of all paths</returns>
        public async Task<StorageEdge[]> GetEdgeAsync()
        {
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                //count the number of rows so that we know how big the array must be
                using SqlCommand countCommand = new SqlCommand("SELECT COUNT(*) FROM StorageEdge;", connection);
                int count = (int)(await countCommand.ExecuteScalarAsync() ?? 0);
                StorageEdge[] edges = new StorageEdge[count];

                //read each row into the array
                using SqlCommand command = new SqlCommand(
                    "SELECT FromNodeId, ToNodeId, Metres FROM StorageEdge ORDER By FromNodeId, ToNodeId;", connection);
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                int index = 0;
                while (index < count && await reader.ReadAsync())
                {
                    edges[index] = new StorageEdge(
                        reader.GetString(reader.GetOrdinal("FromNodeId")),
                        reader.GetString(reader.GetOrdinal("ToNodeId")),
                        reader.GetInt32(reader.GetOrdinal("Metres")));
                    index++;

                }
                return edges;

            }
            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available");
            }
        }
        
        ///<summary>
        ///Gets the storeroom node a costume is kept at, e.g. "N11", or null if the costume doesn't exist.
        ///</summary>
        public async Task<string?> GetCostumeLocationAsync(string costumeId)
        {
            using SqlConnection connection = await _database.GetConnectionAsync();
            try
            {
                using SqlCommand command = new SqlCommand(
                    "SELECT StorageLocation FROM Costumes WHERE CostumeId = @CostumeId;", connection);
                command.Parameters.AddWithValue("@CostumeId", costumeId);
                object? result = await command.ExecuteScalarAsync();
                return result as string;
            }
            catch (SqlException)
            {
                throw new InvalidOperationException("Database is not available");
            }
        }
        
    }
}