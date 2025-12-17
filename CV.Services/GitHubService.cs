using Octokit;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using SearchRepositoryResult = Octokit.SearchRepositoryResult;
using Repository = Octokit.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace CV.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _username;
        private readonly ILogger<GitHubService> _logger;

        public GitHubService(IOptions<GitHubOptions> options, ILogger<GitHubService> logger)
        {
            var gitHubOptions = options.Value;

            if (string.IsNullOrEmpty(gitHubOptions.Token) || string.IsNullOrEmpty(gitHubOptions.Username))
            {
                logger.LogError("GitHub Token or Username is missing in configuration.");
                throw new ArgumentNullException("GitHub Token or Username is missing.");
            }

            _username = gitHubOptions.Username;
            _logger = logger;
            var credentials = new Credentials(gitHubOptions.Token);

            _client = new GitHubClient(new ProductHeaderValue("CV-Portfolio-App"))
            {
                Credentials = credentials
            };

            logger.LogInformation("GitHubService initialized successfully for user {Username}", _username);
        }

        // --- 1. מימוש SearchRepositoriesAsync ---
        public async Task<SearchRepositoryResult> SearchRepositoriesAsync(string? repoName, string? language, string? username)
        {

            string query = repoName ?? "net core";

            { query += $" language:{language}"; }

            if (!string.IsNullOrWhiteSpace(username))

            { query += $" user:{username}"; }

            var request = new Octokit.SearchRepositoriesRequest(query);

            request.SortField = Octokit.RepoSearchSort.Stars;

            request.Order = Octokit.SortDirection.Descending;

            var result = await _client.Search.SearchRepo(request);

            return result; 
           
        }

        // --- 2. מימוש GetPortfolioAsync ---
        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            try
            {
                var options = new ApiOptions { PageSize = 100, StartPage = 1 };

                // שליפה בסיסית של כל הרפוזיטורים עבור המשתמש
                var basicRepos = await _client.Repository.GetAllForUser(_username, options);

                if (basicRepos == null || !basicRepos.Any())
                {
                    return new List<PortfolioItem>();
                }

                // יצירת רשימת משימות (Tasks) לשליפת נתונים נוספים באופן מקבילי
                var portfolioTasks = basicRepos
                    .Select(repo => GetDetailedPortfolioItemAsync(repo))
                    .ToList();

                // המתנה לסיום כל המשימות
                var portfolioItems = await Task.WhenAll(portfolioTasks);

                // החזרת הרשימה (במקרה של שגיאה מקומית, הפונקציה מחזירה אובייקט חלקי במקום null)
                return portfolioItems
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve the full portfolio from GitHub.");
                // מחזיר רשימה ריקה במקרה של כשל כללי (לדוגמה, בעיית רשת)
                return new List<PortfolioItem>();
            }
        }

        /// <summary>
        /// פונקציית עזר שתפקידה לשלוף נתונים מפורטים ולמפות ל-PortfolioItem.
        /// כולל טיפול בשגיאות מקומיות.
        /// </summary>
        private async Task<PortfolioItem> GetDetailedPortfolioItemAsync(Repository repo)
        {
            try
            {
                // יצירת משימות מקביליות לנתונים משלימים
                var languagesTask = _client.Repository.GetAllLanguages(_username, repo.Name);
                var commitsTask = _client.Repository.Commit.GetAll(_username, repo.Name, new ApiOptions { PageSize = 1, StartPage = 1 });
                var prsTask = _client.PullRequest.GetAllForRepository(_username, repo.Name, new PullRequestRequest { State = ItemStateFilter.All });

                await Task.WhenAll(languagesTask, commitsTask, prsTask);

                var languages = languagesTask.Result;
                var commits = commitsTask.Result;
                var prs = prsTask.Result;

                var lastCommitDate = commits.FirstOrDefault()?.Commit.Author.Date ?? repo.UpdatedAt;

                // מיפוי ל-DTO
                return new PortfolioItem
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    HomepageUrl = repo.Homepage,
                    StargazersCount = repo.StargazersCount,
                    Languages = languages.ToDictionary(l => l.Name, l => l.NumberOfBytes),
                    PullRequestsCount = prs.Count,
                    LastCommitDate = lastCommitDate
                };
            }
            catch (Exception ex)
            {
                // תיעוד השגיאה ושליפת ברירת מחדל
                _logger.LogError(ex, "Failed to get detailed information for repository {RepoName}.", repo.Name);
                // החזרת PortfolioItem חלקי עם הנתונים הבסיסיים
                return new PortfolioItem
                {
                    Name = repo.Name,
                    Description = repo.Description + " (Partial Data)",
                    LastCommitDate = repo.UpdatedAt,
                    HtmlUrl = repo.HtmlUrl,
                    StargazersCount = repo.StargazersCount,
                    Languages = new Dictionary<string, long> { { "Incomplete", 0 } },
                    PullRequestsCount = -1
                };
            }
        }

        // --- 3. מימוש GetLastActivityTimeAsync (נדרש ל-Caching) ---
        public async Task<DateTimeOffset> GetLastActivityTimeAsync()
        {
            try
            {
                // שליפת האירועים הציבוריים של המשתמש. נשלוף רק את האחרון (PageSize = 1).
                var options = new ApiOptions { PageSize = 1, StartPage = 1 };

                // שימוש ב-GetAllUserPerformed() כדי לקבל אירועים של המשתמש הספציפי
                var userEvents = await _client.Activity.Events.GetAllUserPerformed(_username, options);

                // אם נמצא אירוע, נחזיר את מועד יצירתו (CreatedAt). אחרת, MinValue.
                return userEvents?.FirstOrDefault()?.CreatedAt ?? DateTimeOffset.MinValue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve last activity time for user {Username}.", _username);
                return DateTimeOffset.MinValue;
            }
        }
    }
}