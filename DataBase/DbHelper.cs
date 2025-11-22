using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;

namespace DataBase
{
    public class DbHelper
    {
        #region Global Declaration
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly string _connectionString;
        private readonly string className = "DbHelper";
        #endregion

        #region Constructors
        public DbHelper(string connectionString)
        {
            _connectionString = connectionString;
        }
        #endregion

        #region Method

        #region ExecuteStoredProcedure
        public List<T> ExecuteStoredProcedure<T>(string spName, Dictionary<string, object> parameters)
        {
            _log.Info("Class :" + className + "ExecuteStoredProcedure - Begin");
            var result = new List<T>();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var dynamicParams = new DynamicParameters();

                    foreach (var param in parameters)
                    {
                        dynamicParams.Add(param.Key, param.Value);
                    }

                    result = connection.Query<T>(
                       spName,
                       dynamicParams,
                       commandType: CommandType.StoredProcedure
                   ).ToList();
                }
            }
            catch (Exception ex)
            {
                _log.Error("Class :" + className + "ExecuteStoredProcedure - Exception ::: ", ex);
            }
            _log.Info("Class :" + className + "ExecuteStoredProcedure - End");
            return result;
        }
        #endregion

        #region ExecuteScalarStoredProcedure
        public object ExecuteScalarStoredProcedure(string spName, Dictionary<string, object> parameters)
        {
            _log.Info("Class :" + className + " ExecuteScalarStoredProcedure - Begin");
            object result = null!;

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var dynamicParams = new DynamicParameters();

                    foreach (var param in parameters)
                    {
                        dynamicParams.Add(param.Key, param.Value);
                    }

                    result = connection.ExecuteScalar(
                        spName,
                        dynamicParams,
                        commandType: CommandType.StoredProcedure
                    )!;
                }
            }
            catch (Exception ex)
            {
                _log.Error("Class :" + className + " ExecuteScalarStoredProcedure - Exception ::: ", ex);
            }

            _log.Info("Class :" + className + " ExecuteScalarStoredProcedure - End");
            return result!;
        }
        #endregion
        #endregion
    }
}
