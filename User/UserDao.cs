using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBase;
using PracticeInterface;
using PracticeModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace User
{
    public class UserDao : IUserDao
    {
        #region GlobalVariables
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType ?? typeof(object));
        private string ClassName = "UserDao";
        private IDBConnection _iDBConnection = null!;
        #endregion

        #region Constructors
        public UserDao(IDBConnection iDBConnection) 
        { 
            _iDBConnection = iDBConnection;
        }
        #endregion

        #region Method
        #region Login
        public bool Login(LoginRequestDto loginRequestDto)
        {
            _log.Info("Class: " + ClassName + " :: Login - Begin");
            bool isverify = false;
            UserDto userDto = new UserDto(); 
            try
            {
                string connectionString = _iDBConnection.GetDatabaseConnection();
                var _dbHelper = new DbHelper(connectionString);
                var parameters = new Dictionary<string, object>
                {
                     { "loginName", loginRequestDto.LoginName }
                };
                userDto = _dbHelper.ExecuteStoredProcedure<UserDto>("SpReadUserDetails", parameters).Single();
                if (userDto != null && userDto.UserLoginName == loginRequestDto.LoginName && loginRequestDto.Password == userDto.UserPassword)
                {
                    isverify = true;
                }
            }
            catch (Exception ex)
            {
                _log.Error("Class: " + ClassName + " :: Login - Error - ", ex);
            }
            _log.Info("Class: " + ClassName + " :: Login - End");
            return isverify;
        }
        #endregion
        #endregion
    }
}
