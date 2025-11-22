using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PracticeInterface;
using PracticeModel;

namespace User
{
    public class User : IUser
    {
        #region GlobalVariables
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType ?? typeof(object));
        private string ClassName = "User";
        private IUserDao _iUserDao = null!;
        #endregion

        #region Constructors
        public User(IUserDao iUserDao)
        {
            _iUserDao = iUserDao;
        }
        #endregion

        #region Method

        #region Login
        public bool Login(LoginRequestDto loginRequestDto)
        {
            _log.Info("Class: " + ClassName + " :: Login - Begin");
            bool isverify = false;
            try
            {
                isverify = _iUserDao.Login(loginRequestDto);
            }
            catch (Exception ex)
            {
                _log.Error("Class: " + ClassName + " :: Login - Error - ",ex);
            }
            _log.Info("Class: " + ClassName + " :: Login - End");
            return isverify;
        }
        #endregion

        #endregion

    }
}
