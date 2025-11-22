using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PracticeModel;

namespace PracticeInterface
{
    public interface IUserDao
    {
        public bool Login(LoginRequestDto loginRequestDto);
    }
}
