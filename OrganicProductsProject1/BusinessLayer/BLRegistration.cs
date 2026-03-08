using Microsoft.Data.SqlClient;
using OrganicProductsProject1.DataLayer;
using OrganicProductsProject1.Models;
using System.Data;

namespace Organic_Products_Project.BussinessLayer
{
    public class BLRegistration
    {
        SqlServerDB sqlConnectionObj = new SqlServerDB();

        // Registration
        public bool RegisterValues(RegistrationClass registration)
        {
            string procedureName = "sp_InsertRegistration";

            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@NAME", registration.NAME),
                new SqlParameter("@EMAIL", registration.EMAIL),
                new SqlParameter("@PASSWARD", registration.PASSWARD),
                new SqlParameter("@MOBILENUMBER", registration.MOBILENUMBER)
            };

            int result = sqlConnectionObj.ExecuteNonQuery(
                procedureName,
                CommandType.StoredProcedure,
                sqlParameters
            );

            return result > 0;
        }

        // Login
        public bool Login(LoginClass login)
        {
            string procedureName = "sp_UserLogin";

            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@EMAIL", login.Email),
                new SqlParameter("@PASSWARD", login.Password)
            };

            DataTable dt = sqlConnectionObj.GetDataTable(
                procedureName,
                CommandType.StoredProcedure,
                sqlParameters
            );

            return dt.Rows.Count > 0; // returns true if login is valid
        }
    }
}