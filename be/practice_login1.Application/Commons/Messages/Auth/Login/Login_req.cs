using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_login1.Application.Commons.Messages.Auth.Login
{
    public class Login_req
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}
