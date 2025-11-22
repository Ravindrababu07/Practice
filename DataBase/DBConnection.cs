using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PracticeInterface;

namespace DataBase
{
    public class DBConnection: IDBConnection
    {
        #region GlobalVariables
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType ?? typeof(object));
        private string ClassName = "DBConnection";
        private IConfiguration _iconfiguration = null!;
        #endregion

        #region Constructors
        public DBConnection(IConfiguration iconfiguration)
        {
            _iconfiguration = iconfiguration;
        }
        #endregion

        #region Method

        #region GetDatabaseConnection
        public string GetDatabaseConnection()
        {
            string? connectionString = string.Empty;
            _log.Info("Class: " + ClassName + "GetDatabaseConnection - Begin");
            try
            {
                connectionString = _iconfiguration.GetConnectionString("DefaultConnection");

                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("Connection string cannot be null or empty.");
                }
            }
            catch (Exception ex)
            {
                _log.Info("Class: " + ClassName + "GetDatabaseConnection - Excpetion ", ex);
            }
            _log.Info("Class: " + ClassName + "GetDatabaseConnection - end");

            return connectionString!;
        }
        #endregion
        #endregion
    }
}
