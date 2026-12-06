using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (!context.Movie.Any())
            {
                context.Movie.AddRange(
                    new Movie
                    {
                        Title = "Top Gun: Maverick",
                        ReleaseDate = DateTime.Parse("2022-05-27"),
                        Genre = "Action",
                        Price = 14.99M,
                        Rating = "PG-13"
                    },
                    new Movie
                    {
                        Title = "The Batman",
                        ReleaseDate = DateTime.Parse("2022-03-04"),
                        Genre = "Action",
                        Price = 13.99M,
                        Rating = "PG-13"
                    },
                    new Movie
                    {
                        Title = "Mission: Impossible - Dead Reckoning",
                        ReleaseDate = DateTime.Parse("2023-07-12"),
                        Genre = "Action",
                        Price = 15.99M,
                        Rating = "PG-13"
                    },
                    new Movie
                    {
                        Title = "John Wick: Chapter 4",
                        ReleaseDate = DateTime.Parse("2023-03-24"),
                        Genre = "Action",
                        Price = 14.99M,
                        Rating = "R"
                    },
                    new Movie
                    {
                        Title = "The Gray Man",
                        ReleaseDate = DateTime.Parse("2022-07-22"),
                        Genre = "Action",
                        Price = 11.99M,
                        Rating = "PG-13"
                    },
                    new Movie
                    {
                        Title = "Barbie",
                        ReleaseDate = DateTime.Parse("2023-07-21"),
                        Genre = "Comedy",
                        Price = 12.99M,
                        Rating = "PG-13"
                    },
                    new Movie
                    {
                        Title = "Free Guy",
                        ReleaseDate = DateTime.Parse("2021-08-13"),
                        Genre = "Comedy",
                        Price = 11.99M,
                        Rating = "PG-13"
                    },
                    new Movie
                    {
                        Title = "The Lost City",
                        ReleaseDate = DateTime.Parse("2022-03-25"),
                        Genre = "Comedy",
                        Price = 10.99M,
                        Rating = "PG-13"
                    }
                );

                context.SaveChanges();
            }

            if (!context.AppUser.Any())
            {
                context.AppUser.AddRange(
                    new AppUser { Name = "Alice" },
                    new AppUser { Name = "Bob" },
                    new AppUser { Name = "Charlie" }
                );

                context.SaveChanges();
            }

            // Seed Ratings
            if (!context.UserRating.Any())
            {
                context.UserRating.AddRange(

                    // Alice
                    new UserRating
                    {
                        UserId = 1,
                        MovieId = 1,
                        Stars = 5
                    },

                    // Bob
                    new UserRating
                    {
                        UserId = 2,
                        MovieId = 2,
                        Stars = 3
                    },

                    // Charlie
                    new UserRating
                    {
                        UserId = 3,
                        MovieId = 3,
                        Stars = 4
                    },

                    new UserRating
                    {
                        UserId = 2,
                        MovieId = 1,
                        Stars = 4
                    },

                    new UserRating
                    {
                        UserId = 1,
                        MovieId = 2,
                        Stars = 2
                    },

                    new UserRating
                    {
                        UserId = 2,
                        MovieId = 3,
                        Stars = 5
                    },

                    new UserRating
                    {
                        UserId = 1,
                        MovieId = 4,
                        Stars = 5
                    },

                    new UserRating
                    {
                        UserId = 2,
                        MovieId = 5,
                        Stars = 3
                    }
                );

                context.SaveChanges();
            }
        }
    }
}