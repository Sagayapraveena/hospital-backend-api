using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;

namespace tecktalk.dbengine
{
    public interface IMySqlServerHanlder
    {
        int ExecuteNonQueryWithInsertedId(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null);
        int ExecuteNonQuery(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null);
        DataTable ExecuteTable(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null);
        object ExecuteScalar(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null);
        MySqlDataReader ExecuteReader(string query, CommandType commandType, MySqlParameter[] parameters = null);
    }

    /// <summary>
    /// Sql server Handler
    /// </summary>
    /// <seealso cref="DynamicForms.DBEngine.ISqlServerHanlder" />
    public class MySQLServerHandler : IMySqlServerHanlder
    {
        public string Sconnection = "";
        public MySQLServerHandler(IConfiguration configuration)
        {
            Sconnection = configuration.GetConnectionString("ConnStrings");

        }
        public int ExecuteNonQuery(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null)
        {
            int result = new int();
            using (MySqlConnection connection = new MySqlConnection(Sconnection))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand(sQuery, connection);
                command.CommandType = commandType;

                if (objSqlPar != null)
                    command.Parameters.AddRange(objSqlPar);



                result = command.ExecuteNonQuery();    // To return the Objects  int ,string
                connection.Close();
            }
            return result;

        }
        public MySqlDataReader ExecuteReader(string query, CommandType commandType, MySqlParameter[] parameters = null)
        {
            MySqlConnection connection = new MySqlConnection(Sconnection);
            MySqlCommand command = new MySqlCommand(query, connection)
            {
                CommandType = commandType
            };

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open(); // Open connection here

            return command.ExecuteReader(CommandBehavior.CloseConnection); // This will close the connection when the reader is done
        }
        public DataTable ExecuteTable(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null)
        {
            DataTable table = new DataTable();
            using (
                MySqlConnection connection = new MySqlConnection(Sconnection))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand(sQuery, connection);
                command.CommandType = commandType;
                if (objSqlPar != null)
                    command.Parameters.AddRange(objSqlPar);

                MySqlDataAdapter adpt = new MySqlDataAdapter(command);  /// To return data table, datatset
				adpt.Fill(table);
                connection.Close();
            }
            return table;
        }
        public object ExecuteScalar(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null)
        {
            object obj = new object();

            using (MySqlConnection connection = new MySqlConnection(Sconnection))
            {
                connection.Open();

                MySqlCommand command = new MySqlCommand(sQuery, connection);
                command.CommandType = commandType;

                if (objSqlPar != null)
                    command.Parameters.AddRange(objSqlPar);

                obj = command.ExecuteScalar();    // To return the Objects  int ,string
                connection.Close();
            }

            return obj;

        }
        public int ExecuteNonQueryWithInsertedId(string sQuery, CommandType commandType = CommandType.Text, MySqlParameter[] objSqlPar = null)
        {
            int insertedId = -1; // Initialize with a default value

            using (MySqlConnection connection = new MySqlConnection(Sconnection))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand(sQuery, connection);
                command.CommandType = commandType;

                if (objSqlPar != null)
                    command.Parameters.AddRange(objSqlPar);

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    // The insert was successful, get the last inserted ID
                    command.CommandText = "SELECT LAST_INSERT_ID();";
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        insertedId = Convert.ToInt32(result);
                    }
                }

                connection.Close();
            }

            return insertedId;
        }
    }
}
