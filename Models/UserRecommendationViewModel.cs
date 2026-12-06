namespace MvcMovie.Models;

/// <summary>Contains a user's favorite genre and movie recommendations.</summary>
public sealed record UserRecommendationViewModel(
    string UserName,
    string? FavoriteGenre,
    IReadOnlyList<MovieRecommendationViewModel> Recommendations);

/// <summary>Contains a recommended movie and its average star rating.</summary>
public sealed record MovieRecommendationViewModel(string Title, double AverageStars);
