using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_login1.Application.Commons.Messages
{
    public class ResponseMessage
    {
        public required string res_des { get; set; }
        public required string res_code { get; set; }
    }
}
