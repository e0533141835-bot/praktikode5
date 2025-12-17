using CV.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

// הגדרת המחלקה כ-Controller והגדרת ה-Route הבסיסי
[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase // נשתמש ב-ControllerBase כי זו מחלקת API ולא מחלקה של View
{
    private readonly IGitHubService _gitHubService;

    // הזרקת IGitHubService לתוך ה-Controller באמצעות Constrcutor Injection
    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    // --- 1. GetPortfolio Endpoint ---
    // מחזיר את תיק העבודות האישי של המשתמש (ממופה ל-PortfolioItem)
    [HttpGet("portfolio")]
    [ProducesResponseType(typeof(List<PortfolioItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPortfolio()
    {
        // הפעלת הלוגיקה העסקית בשירות שהוזרק
        var portfolioItems = await _gitHubService.GetPortfolioAsync();

        // החזרת רשימת הפריטים כ-HTTP 200 OK
        return Ok(portfolioItems);
    }

    // --- 2. SearchRepositories Endpoint ---
    // מאפשר חיפוש רפוזיטורים ציבוריים עם סינון אופציונלי
    [HttpGet("search")]
    [ProducesResponseType(typeof(Octokit.SearchRepositoryResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchRepositories(
        [FromQuery] string? repoName,
        [FromQuery] string?language,
        [FromQuery] string? username)




    {

        repoName = string.IsNullOrWhiteSpace(repoName) ? null : repoName.Trim();
        language = string.IsNullOrWhiteSpace(language) ? null :language.Trim();
        username = string.IsNullOrWhiteSpace(username) ? null : username.Trim();
        // הפעלת לוגיקת החיפוש בשירות שהוזרק
        //var searchResult = await _gitHubService.SearchRepositoriesAsync(repoName, language, username);
        var searchResult = await _gitHubService.SearchRepositoriesAsync(repoName, language, username);
        // החזרת תוצאות החיפוש (כולל מטא-דאטה) כ-HTTP 200 OK
        return Ok(searchResult);
    }
}