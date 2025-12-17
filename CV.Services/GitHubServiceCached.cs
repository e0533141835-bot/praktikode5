////using Microsoft.Extensions.Caching.Memory;
////using Microsoft.Extensions.Logging;
////using System.Collections.Generic;
////using System.Threading.Tasks;
////using System;
////using Octokit; // נחוץ עבור SearchRepositoryResult

////namespace CV.Services
////{
////    public class GitHubServiceCached : IGitHubService
////    {
////        private readonly IGitHubService _decoratedService;
////        private readonly IMemoryCache _cache;
////        private readonly ILogger<GitHubServiceCached> _logger;

////        // מפתחות לניהול ה-Cache
////        private const string PortfolioKey = "UserPortfolio";
////        private const string LastFetchTimeKey = "PortfolioLastFetchTime";

////        public GitHubServiceCached(
////            IGitHubService decoratedService,
////            IMemoryCache cache,
////            ILogger<GitHubServiceCached> logger)
////        {
////            _decoratedService = decoratedService;
////            _cache = cache;
////            _logger = logger;
////        }

////        public async Task<List<PortfolioItem>> GetPortfolioAsync()
////        {
////            // 1. בדיקת עדכון אחרון ב-GitHub
////            // הקריאה נעשית לשירות הבסיסי _decoratedService
////            var lastActivityTime = await _decoratedService.GetLastActivityTimeAsync();

////            // 2. ניסיון שליפה מה-Cache
////            _cache.TryGetValue(PortfolioKey, out List<PortfolioItem> portfolioItems);
////            _cache.TryGetValue(LastFetchTimeKey, out DateTimeOffset lastFetchTime);

////            // 3. לוגיקת החלטה (האתגר):
////            // האם צריך לשלוף מחדש? (Cache ריק OR הפעילות האחרונה חדשה יותר מה-Cache)
////            if (portfolioItems == null || !portfolioItems.Any() || lastActivityTime > lastFetchTime)
////            {
////                // ... (לוגיקה של טעינה מחדש ושמירה ב-Cache כפי שהוסבר קודם) ...

////                // 4. קריאה לשירות הבסיסי (שליפה מ-GitHub)
////                portfolioItems = await _decoratedService.GetPortfolioAsync();

////                // 5. שמירת נתונים חדשים ב-Cache
////                if (portfolioItems != null && portfolioItems.Any())
////                {
////                    var cacheEntryOptions = new MemoryCacheEntryOptions()
////                        .SetAbsoluteExpiration(TimeSpan.FromHours(24));

////                    // שמירת הפורטפוליו
////                    _cache.Set(PortfolioKey, portfolioItems, cacheEntryOptions);

////                    // שמירת זמן הטעינה הנוכחי (משמש לבדיקה הבאה)
////                    _cache.Set(LastFetchTimeKey, DateTimeOffset.UtcNow, cacheEntryOptions);

////                    _logger.LogInformation("Portfolio retrieved and refreshed in cache. New cache time set.");
////                }
////            }
////            else
////            {
////                _logger.LogInformation("Portfolio retrieved from cache. Data is still fresh.");
////            }

////            return portfolioItems;
////        }

////        // --- מימוש חובה של הממשק (מעביר לשירות המקורי) ---
////        public Task<SearchRepositoryResult> SearchRepositoriesAsync(string repoName, string language, string username)
////        {
////            return _decoratedService.SearchRepositoriesAsync(repoName, language, username);
////        }

////        // --- מימוש חובה של הממשק (מעביר לשירות המקורי) ---
////        public Task<DateTimeOffset> GetLastActivityTimeAsync()
////        {
////            // ה-Decorator לא צריך לבצע קריאת פעילות משלו, אלא להשתמש בזה של השירות המקורי
////            return _decoratedService.GetLastActivityTimeAsync();
////        }
////    }
////}

//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.Logging;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using System;
//using System.Linq;
//using Octokit; // חובה עבור SearchRepositoryResult

//namespace CV.Services
//{
//    public class GitHubServiceCached : IGitHubService
//    {
//        private readonly IGitHubService _decoratedService;
//        private readonly IMemoryCache _cache;
//        private readonly ILogger<GitHubServiceCached> _logger;

//        // מפתחות לניהול ה-Cache
//        private const string PortfolioKey = "UserPortfolio";
//        private const string LastFetchTimeKey = "PortfolioLastFetchTime";

//        public GitHubServiceCached(
//            IGitHubService decoratedService,
//            IMemoryCache cache,
//            ILogger<GitHubServiceCached> logger)
//        {
//            _decoratedService = decoratedService;
//            _cache = cache;
//            _logger = logger;
//        }

//        public async Task<List<PortfolioItem>> GetPortfolioAsync()
//        {
//            // 1. בדיקת עדכון אחרון ב-GitHub באמצעות השירות המקורי
//            var lastActivityTime = await _decoratedService.GetLastActivityTimeAsync();

//            // 2. ניסיון שליפה מה-Cache
//            _cache.TryGetValue(PortfolioKey, out List<PortfolioItem> portfolioItems);
//            _cache.TryGetValue(LastFetchTimeKey, out DateTimeOffset lastFetchTime);

//            // 3. לוגיקת החלטה (ה-Freshness Challenge):
//            // האם ה-Cache ריק? OR האם הפעילות האחרונה (lastActivityTime) חדשה יותר מזמן הטעינה שלנו (lastFetchTime)?
//            if (portfolioItems == null || !portfolioItems.Any() || lastActivityTime > lastFetchTime)
//            {
//                _logger.LogInformation("Cache miss or data is stale. Fetching fresh portfolio from GitHub.");

//                // קריאה לשירות הבסיסי (שליפה מ-GitHub)
//                portfolioItems = await _decoratedService.GetPortfolioAsync();

//                // 4. שמירת נתונים חדשים ב-Cache
//                if (portfolioItems != null && portfolioItems.Any())
//                {
//                    // הגדרה לזמן שמירה ארוך (24 שעות), כי אנחנו כבר מנהלים את ה"טריות" בעצמנו
//                    var cacheEntryOptions = new MemoryCacheEntryOptions()
//                        .SetAbsoluteExpiration(TimeSpan.FromHours(24));

//                    _cache.Set(PortfolioKey, portfolioItems, cacheEntryOptions);

//                    // שמירת זמן הטעינה הנוכחי (לצורך השוואה בפעם הבאה)
//                    _cache.Set(LastFetchTimeKey, DateTimeOffset.UtcNow, cacheEntryOptions);

//                    _logger.LogInformation("Portfolio refreshed and saved to cache.");
//                }
//            }
//            else
//            {
//                _logger.LogInformation("Portfolio retrieved from cache. Data is considered fresh.");
//            }

//            return portfolioItems;
//        }

//        // --- מימוש שאר הממשק (מעביר לשירות המקורי) ---
//        public Task<SearchRepositoryResult> SearchRepositoriesAsync(string repoName, string language, string username)
//        {
//            return _decoratedService.SearchRepositoriesAsync(repoName, language, username);
//        }

//        public Task<DateTimeOffset> GetLastActivityTimeAsync()
//        {
//            // ה-Decorator מעביר את הקריאה ל-Service המקורי.
//            return _decoratedService.GetLastActivityTimeAsync();
//        }
//    }
//}



using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using Octokit; // חובה עבור SearchRepositoryResult

namespace CV.Services
{
    // 
    public class GitHubServiceCached : IGitHubService
    {
        // ה-Service שעליו אנו עוטפים את לוגיקת ה-Cache.
        private readonly IGitHubService _decoratedService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<GitHubServiceCached> _logger;

        // מפתחות לניהול ה-Cache
        private const string PortfolioKey = "UserPortfolio";
        private const string LastFetchTimeKey = "PortfolioLastFetchTime";

        public GitHubServiceCached(
            IGitHubService decoratedService,
            IMemoryCache cache,
            ILogger<GitHubServiceCached> logger)
        {
            // חשוב: ה-decoratedService הוא המימוש הבסיסי (GitHubService)
            _decoratedService = decoratedService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            // 1. בדיקת עדכון אחרון ב-GitHub באמצעות השירות המקורי
            var lastActivityTime = await _decoratedService.GetLastActivityTimeAsync();

            // 2. ניסיון שליפה מה-Cache
            _cache.TryGetValue(PortfolioKey, out List<PortfolioItem>? portfolioItems);
            _cache.TryGetValue(LastFetchTimeKey, out DateTimeOffset lastFetchTime);

            // ברירת מחדל לזמן אחרון אם לא נמצא ב-Cache
            if (lastFetchTime == default(DateTimeOffset))
            {
                lastFetchTime = DateTimeOffset.MinValue;
            }

            // 3. לוגיקת החלטה (ה-Freshness Challenge):
            // האם ה-Cache ריק? OR האם הפעילות האחרונה (lastActivityTime) חדשה יותר מזמן הטעינה שלנו (lastFetchTime)?
            if (portfolioItems == null || !portfolioItems.Any() || lastActivityTime > lastFetchTime)
            {
                _logger.LogInformation("Cache miss or data is stale (Last Activity: {LA}, Last Fetch: {LF}). Fetching fresh portfolio.", lastActivityTime, lastFetchTime);

                // קריאה לשירות הבסיסי (שליפה מ-GitHub)
                portfolioItems = await _decoratedService.GetPortfolioAsync();

                // 4. שמירת נתונים חדשים ב-Cache
                if (portfolioItems != null && portfolioItems.Any())
                {
                    // הגדרה לזמן שמירה ארוך (24 שעות), כי אנחנו מנהלים את ה"טריות" בעצמנו
                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(TimeSpan.FromHours(24));

                    _cache.Set(PortfolioKey, portfolioItems, cacheEntryOptions);

                    // שמירת זמן הטעינה הנוכחי (לצורך השוואה בפעם הבאה)
                    _cache.Set(LastFetchTimeKey, DateTimeOffset.UtcNow, cacheEntryOptions);

                    _logger.LogInformation("Portfolio refreshed and saved to cache.");
                }
            }
            else
            {
                _logger.LogInformation("Portfolio retrieved from cache. Data is considered fresh (Last Activity: {LA}, Last Fetch: {LF}).", lastActivityTime, lastFetchTime);
            }

            // אם portfolioItems הוא null (כשל בשליפה), נחזיר רשימה ריקה
            return portfolioItems ?? new List<PortfolioItem>();
        }

        // --- מימוש שאר הממשק (מעביר לשירות המקורי) ---
        // SearchRepositoriesAsync לא צריך Cache, הוא דינמי
        public Task<SearchRepositoryResult> SearchRepositoriesAsync(string repoName, string language, string username)
        {
            return _decoratedService.SearchRepositoriesAsync(repoName, language, username);
        }

        // GetLastActivityTimeAsync לא צריך להיות מחובר ל-Cache משל עצמו, הוא תמיד צריך להיות טרי.
        public Task<DateTimeOffset> GetLastActivityTimeAsync()
        {
            return _decoratedService.GetLastActivityTimeAsync();
        }
    }
}