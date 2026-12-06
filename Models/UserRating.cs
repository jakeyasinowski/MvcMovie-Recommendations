namespace MvcMovie.Models;

public class UserRating
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public AppUser? User { get; set; }

    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    public int Stars { get; set; }
}