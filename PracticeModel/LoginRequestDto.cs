using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeModel
{
    public class LoginRequestDto
    {
        /// <summary>
        /// LoginName
        /// </summary>
        public String? LoginName { get; set; }
        /// <summary>
        /// Password
        /// </summary>
        public String? Password { get; set; }
    }
}
