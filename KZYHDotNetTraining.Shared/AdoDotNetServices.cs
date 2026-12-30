using System.Data;
using System.Data.SqlClient;

namespace KZYHDotNetTraining.Shared
{
    public class AdoDotNetServices
    {
        public readonly string _connectionString;
        public AdoDotNetServices(string connectionString)
        {
            _connectionString = connectionString;
        }
        public DataTable Query(string query, params SqlParameterModel[] sqlParameters)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            SqlCommand cmd = new SqlCommand(query, connection);
            if(sqlParameters != null)
            {
                foreach (var sqlParameter in sqlParameters)
                {
                    cmd.Parameters.AddWithValue(sqlParameter.ParameterName, sqlParameter.Value);
                }
            }
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            connection.Close();
            return dt;
        }

        public int ExecuteQuery(string query, params SqlParameterModel[] sqlParameters)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            SqlCommand cmd = new SqlCommand(query, connection);
            if (sqlParameters != null)
            {
                foreach (var sqlParameter in sqlParameters)
                {
                    cmd.Parameters.AddWithValue(sqlParameter.ParameterName, sqlParameter.Value);
                }
            }
            var result = cmd.ExecuteNonQuery();
            connection.Open();
            return result ;
        }
    }

    public class SqlParameterModel
    {
        public string ParameterName { get; set; }
        public object Value { get; set; }

        public SqlParameterModel() { }
        public SqlParameterModel(string parameterName, object value)
        {
            ParameterName = parameterName;
            Value = value;
        }

    }
}
