//using Octokit;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CV.Services
//{
//    public interface IGitHubService
//    {
//        // מחזירה רשימה של פריטי פורטפוליו (ה-DTO שיצרנו).
//        Task<List<PortfolioItem>> GetPortfolioAsync();

//        // מקבלת פרמטרים אופציונליים לחיפוש ומחזירה תוצאות Octokit.
//        Task<SearchRepositoryResult> SearchRepositoriesAsync(string repoName, string language, string username);

//        // --- חדש: שליפת זמן הפעילות האחרונה ב-GitHub ---
//        Task<DateTimeOffset> GetLastActivityTimeAsync();
//    }
//}


using Octokit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CV.Services
{
    public interface IGitHubService
    {
        // מחזירה רשימה של פריטי פורטפוליו (ה-DTO שיצרנו).
        Task<List<PortfolioItem>> GetPortfolioAsync();

        // מקבלת פרמטרים אופציונליים לחיפוש ומחזירה תוצאות Octokit.
        Task<SearchRepositoryResult> SearchRepositoriesAsync(string? repoName, string? language, string? username);

        // שליפת זמן הפעילות האחרונה ב-GitHub (נדרש לאתגר ה-Caching)
        Task<DateTimeOffset> GetLastActivityTimeAsync();
    }
}