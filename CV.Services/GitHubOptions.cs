//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CV.Services
//{
//    public class GitHubOptions
//    {
//        public string Username { get; set; } = null!;
//        public string Token { get; set; } = null!;
//    }
//}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CV.Services
{
    public class GitHubOptions
    {
        // חובה! אם אלו null, ה-Service ייכשל.
        public string Username { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}