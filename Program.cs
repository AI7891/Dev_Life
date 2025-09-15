using Microsoft.Data.SqlClient;
using System.Data.Common;
// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");

/*to link back to the db
 * defin the path content thourgh the ip number
 * autentification data etc..
 */
string connectionstring = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ADO;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
SqlConnection connection = new SqlConnection(connectionstring);
try
{
connection.Open();
}
catch (SqlException ex)
{
    Console.WriteLine($"db connection error: {ex.Message}");
}
if (connection.State == System.Data.ConnectionState.Open)
{
    string sqlQuery = "SELECT id, Title, Body FROM JOKES";
    DbCommand command = connection.CreateCommand();
    command.CommandText = sqlQuery;
    /*command.CommandText = System.Data.CommandType.StoredProcedure.ToString();*/
    DbDataReader reader = command.ExecuteReader();
    while (reader.Read()) 
    {
        int? id = reader["ID"] == DBNull.Value? null: (int?)reader["ID"];
        string title = reader["title"] == DBNull.Value? "":reader["title"].ToString();
        string body = reader["body"] == DBNull.Value?"":reader["body"].ToString(); 
        Console.WriteLine(title,body);
    }

    try
    {
        connection.Close();
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"db connection error: {ex.Message}");
    }
}