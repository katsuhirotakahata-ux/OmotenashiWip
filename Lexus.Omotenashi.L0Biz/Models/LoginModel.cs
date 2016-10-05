using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class LoginModel
    {
        public string Id { get; set; }
        public string Password { get; set; }
        public string ReturnUrl { get; set; }
        public string Message { get; set; }
    }
}
