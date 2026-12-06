using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class UsersController : Controller
{
    private readonly MvcMovieContext _context;

    public UsersController(MvcMovieContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.AppUser
            .OrderBy(user => user.Name)
            .ThenBy(user => user.Id)
            .ToListAsync();

        return View(users);
    }

    public async Task<IActionResult> Recommend(int id, CancellationToken cancellationToken)
    {
        var recommendations = await GetRecommendationsAsync(id, cancellationToken);
        if (recommendations == null)
        {
            return NotFound();
        }

        return View(recommendations);
    }

    [HttpGet("/api/users/{id:int}/recommendations")]
    [ProducesResponseType(typeof(UserRecommendationViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserRecommendationViewModel>> GetRecommendations(
        int id,
        CancellationToken cancellationToken)
    {
        var recommendations = await GetRecommendationsAsync(id, cancellationToken);
        if (recommendations == null)
        {
            return NotFound();
        }

        return Ok(recommendations);
    }

    private async Task<UserRecommendationViewModel?> GetRecommendationsAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var user = await _context.AppUser
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
        if (user == null)
        {
            return null;
        }

        var userRatings = await _context.UserRating
            .Where(rating => rating.UserId == id)
            .Include(rating => rating.Movie)
            .ToListAsync(cancellationToken);

        var favoriteGenre = userRatings
            .Where(rating => rating.Movie?.Genre != null)
            .GroupBy(rating => rating.Movie!.Genre!)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Select(group => group.Key)
            .FirstOrDefault();

        var recommendations = new List<MovieRecommendationViewModel>();
        if (favoriteGenre != null)
        {
            var ratedMovieIds = userRatings.Select(rating => rating.MovieId).ToList();
            var averageRatings = await _context.UserRating
                .GroupBy(rating => rating.MovieId)
                .Select(group => new
                {
                    MovieId = group.Key,
                    AverageStars = group.Average(rating => (double)rating.Stars)
                })
                .ToDictionaryAsync(rating => rating.MovieId, rating => rating.AverageStars, cancellationToken);

            var candidateMovies = await _context.Movie
                .Where(movie => movie.Genre == favoriteGenre && !ratedMovieIds.Contains(movie.Id))
                .ToListAsync(cancellationToken);

            recommendations = candidateMovies
                .Where(movie => averageRatings.ContainsKey(movie.Id))
                .Select(movie => new MovieRecommendationViewModel(
                    movie.Title!,
                    averageRatings[movie.Id]))
                .OrderByDescending(movie => movie.AverageStars)
                .ThenBy(movie => movie.Title)
                .Take(2)
                .ToList();
        }

        return new UserRecommendationViewModel(user.Name, favoriteGenre, recommendations);
    }
}
