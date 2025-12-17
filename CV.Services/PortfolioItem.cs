//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CV.Services
//{
//    public class PortfolioItem
//    {
//        public string Name { get; set; }
//        public string Description { get; set; }
//        public DateTimeOffset LastCommitDate { get; set; }
//        public int StargazersCount { get; set; } // מספר כוכבים
//        public int PullRequestsCount { get; set; }
//        public string HtmlUrl { get; set; } // קישור ל-Repo ב-GitHub
//        public string HomepageUrl { get; set; } // קישור לאתר ה-Repo (אם יש)
//        public Dictionary<string, long> Languages { get; set; } // מילון: שם שפה | כמות בייטים
//    }
//}


using System;
using System.Collections.Generic;

namespace CV.Services
{
    public class PortfolioItem
    {
        public string Name { get; set; }
        public string? Description { get; set; } // מאפשר ערך Null
        public DateTimeOffset LastCommitDate { get; set; }
        public int StargazersCount { get; set; } // מספר כוכבים
        public int PullRequestsCount { get; set; }
        public string HtmlUrl { get; set; } // קישור ל-Repo ב-GitHub
        public string? HomepageUrl { get; set; } // קישור לאתר ה-Repo (אם יש)
        // מילון: שם שפה | כמות בייטים (long)
        public Dictionary<string, long> Languages { get; set; } = new Dictionary<string, long>();
    }
}