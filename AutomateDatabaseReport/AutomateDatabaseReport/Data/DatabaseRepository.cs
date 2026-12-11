using AutomateDatabaseReport.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutomateDatabaseReport.Data
{
    public class DatabaseRepository
    {
        private readonly IConfiguration _configuration;


        public DatabaseRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        //Create service get Person data
        public async Task<List<Person>> GetPersonData()
        {
            // Create an empty list to store the details of people
            var persons = new List<Person>();

            // Get the database connection string from the appsettings.json file
            // This string tells our program where the database is located
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            // Create a connection object to connect our program to the SQL Server database
            var connection = new SqlConnection(connectionString);

            // Open the connection to the database
            // OpenAsync() opens the connection without blocking the program while it waits
            await connection.OpenAsync();

            // Write an SQL query to select the required columns from the Persons table
            // We want to get the person's ID, name, email address, and home address
            string query = "SELECT PersonID, PersonName, Email, Address FROM Persons";

            // Create a command object that contains the SQL query and database connection
            // This command tells the database what information we want
            var command = new SqlCommand(query, connection);

            // Execute the SQL query and get the data returned by the database
            // The reader will allow us to read the returned records one by one
            var reader = await command.ExecuteReaderAsync();

            //read add 1-by-1 in Person list fields
            while (await reader.ReadAsync())
            {
                //add each person data in persons list one by one
                persons.Add(new Person
                {
                    PersonID = reader.GetGuid(reader.GetOrdinal("PersonID")),
                    PersonName = reader.GetString(1),
                    Email = reader.GetString(2),
                    Address = reader.GetString(3)
                });
            }

            return persons;
        }

    }
}
