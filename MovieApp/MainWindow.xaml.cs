using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace MovieApp
{
    public partial class MainWindow : Window
    {
        private readonly IMovieService _service = new MockMovieService();
        public ObservableCollection<Movie> Movies { get; } = new ObservableCollection<Movie>();
              
        public Movie SelectedMovie { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Reload(_service.GetMovies());

            DataContext = this;
        }

        private void Reload(IEnumerable<Movie> source)
        {
           Movies.Clear();
            foreach (var movie in source)
                Movies.Add(movie);
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            Reload(_service.GetMovies());
             ResultText.Text = string.Empty;
        }

        private void SearchByTitle_Click(object sender, RoutedEventArgs e)
        {
            string search = TitleSearchBox.Text ?? string.Empty;

            var filtered = _service.GetMovies()
                .Where(m => m.Title.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            Reload(filtered);
             ResultText.Text = $"Count: {Movies.Count}";
        }

        private void FilterByRating_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(RatingInputBox.Text, out double threshold))
            {
                var filtered = _service.GetMovies()
                    .Where(m => m.Rating > threshold);
                Reload(filtered);
                ResultText.Text = $"Count: {Movies.Count}";
            }
        }

        private void FilterByYear_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(YearInputBox.Text, out int year))
            {
                var filtered = _service.GetMovies()
                    .Where(m => m.Year == year);
                Reload(filtered);
                ResultText.Text = $"Count: {Movies.Count}";
            }
        }

        private void SortByRating_Click(object sender, RoutedEventArgs e)
        {
            var sorted = Movies
                    .OrderByDescending(m => m.Rating)
                    .ToList();

           Reload(sorted);
           
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            if(!Movies.Any()) return;
            var count = Movies.Count;
            var avg = Movies.Average(m => m.Rating);
            var max = Movies.Max(m => m.Rating);
            ResultText.Text = $"Count: {count}, Avg: {avg:F1}, Max: {max:F1}";
        }

        private void CheckExists_Click(object sender, RoutedEventArgs e)
        {
            string title = CheckTitleBox.Text ?? string.Empty;

            bool exists = Movies.Any(m =>
                string.Equals(m.Title, title, StringComparison.OrdinalIgnoreCase));

            ResultText.Text = exists ? "Found" : "Not found";
        }
        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedMovie != null)
            {
                _service.DeleteMovie(SelectedMovie);
                Reload(_service.GetMovies());
                ResultText.Text = $"Deleted: {SelectedMovie.Title}";
            }
            else
            {
                ResultText.Text = "No movie selected";
            }
        }
    }
}