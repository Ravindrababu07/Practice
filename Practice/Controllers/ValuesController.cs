using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticeInterface;
using PracticeModel;

namespace Practice.Controllers
{
    /// <summary>
    /// ValuesController
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        #region GlobalVariables
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType ?? typeof(object));
        private string ClassName = "ValuesController";
        private IUser _iUser = null!;
        #endregion

        #region Constructors
        public ValuesController(IUser iUser)
        {
            _iUser = iUser;
        }
        #endregion


        #region Methods

        #region LogIn
        /// <summary>
        /// LogIn
        /// </summary>
        /// <param name="loginRequestDto"></param>
        /// <returns></returns>
        [HttpPost, Route("login")]
        public IActionResult LogIn(LoginRequestDto loginRequestDto)
        {
            _log.Info("Class: " + ClassName + " :: Login - Begin");
            bool isVerfy = false;
            try
            {
                isVerfy = _iUser.Login(loginRequestDto);
            }
            catch (Exception ex) 
            {
                _log.Error("Class: " + ClassName + " :: Login :: Error - ", ex);
            }
            _log.Info("Class: " + ClassName + " :: Login - End");
            return Ok(isVerfy);
        }
        #endregion

        #endregion
    }
}
