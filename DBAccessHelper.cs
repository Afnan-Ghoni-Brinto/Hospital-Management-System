using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testHMS
{
    public class Result
    {
        public bool HasError { get; set; }
        public string Message { get; set; }
        public DataTable Data { get; set; }
    }
    public class DbAccessHelper
    {
        public static SqlConnection con = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=HospitalManagementSystem;Integrated Security=True");
        public static Result GetQueryData(string query)
        {
            var result = new Result();
            if (string.IsNullOrWhiteSpace(query))
            {
                result.HasError = true;
                result.Message = "Query cannot be empty";
                return result;
            }
            try
            {
                con.Open();
                SqlDataAdapter adp = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                DataTable dt = ds.Tables[0];
                result.Data = dt;

            }
            catch (Exception e)
            {
                result.HasError = true;
                result.Message = e.Message;
            }
            finally { con.Close(); }
            return result;
        }
        public static Result ExecuteNonResultQuery(string query)
        {
            var result = new Result();
            if (string.IsNullOrWhiteSpace(query))
            {
                result.HasError = true;
                result.Message = "Query cannot be empty";
                return result;
            }
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                result.HasError = true;
                result.Message = e.Message;
            }
            finally { con.Close(); }
            return result;
        }

    }
}
