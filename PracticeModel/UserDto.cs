using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeModel
{
    public class UserDto
    {
        /// <summary>
        /// UserId
        /// </summary>
        public int UserId { get; set; }
        /// <summary>
        /// UserLoginName
        /// </summary>
        public string? UserLoginName { get; set; }
        /// <summary>
        /// UserFirstName
        /// </summary>
        public string? UserFirstName { get; set; }
        /// <summary>
        /// UserLastName
        /// </summary>
        public string? UserLastName { get; set; }
        /// <summary>
        /// UserPassword
        /// </summary>
        public string? UserPassword { get; set; }

    }
}
