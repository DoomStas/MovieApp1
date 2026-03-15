using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp
{
    public interface IMovieService
    {
        List<Movie> GetMovies();
        void DeleteMovie(Movie movie);
    }

    public class MockMovieService : IMovieService
    {
        private readonly List<Movie> _movies = new List<Movie>
        {
            new Movie { Title = "Inception", Genre = "Sci-Fi", Rating = 8.8, Year = 2010, Duration = 148 },
            new Movie { Title = "The Dark Knight", Genre = "Action", Rating = 9.0, Year = 2008, Duration = 152 },
            new Movie { Title = "Interstellar", Genre = "Sci-Fi", Rating = 8.6, Year = 2014, Duration = 169 },
            new Movie { Title = "Parasite", Genre = "Drama", Rating = 8.5, Year = 2019, Duration = 132 },
            new Movie { Title = "Avengers: Endgame", Genre = "Action", Rating = 8.4, Year = 2019, Duration = 181 },
            new Movie { Title = "Joker", Genre = "Drama", Rating = 8.4, Year = 2019, Duration = 122 },
            new Movie { Title = "Tenet", Genre = "Sci-Fi", Rating = 7.3, Year = 2020, Duration = 150 },
            new Movie { Title = "Gladiator", Genre = "Action", Rating = 8.5, Year = 2000, Duration = 155 },
            new Movie { Title = "The Matrix", Genre = "Sci-Fi", Rating = 8.7, Year = 1999, Duration = 136 },
            new Movie { Title = "Whiplash", Genre = "Drama", Rating = 8.5, Year = 2014, Duration = 107 },
            new Movie { Title = "The Godfather", Genre = "Crime", Rating = 9.2, Year = 1972, Duration = 175 },
            new Movie { Title = "The Social Network", Genre = "Biography", Rating = 7.7, Year = 2010, Duration = 120 },
            new Movie { Title = "Dune", Genre = "Sci-Fi", Rating = 8.0, Year = 2021, Duration = 155 },
            new Movie { Title = "Top Gun: Maverick", Genre = "Action", Rating = 8.3, Year = 2022, Duration = 130 }
        };

        public List<Movie> GetMovies() => _movies;

        public void DeleteMovie(Movie movie) => _movies.Remove(movie);
    }
}
