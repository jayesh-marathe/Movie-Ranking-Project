using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieRankingSystem.Data;
using MovieRankingSystem.ML;
using MovieRankingSystem.Models;
using System.Diagnostics;
namespace MovieRankingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly RankingService _rankingService;
        public HomeController(AppDbContext context, RankingService rankingService)
        {
            _context = context;
            _rankingService = rankingService;
        }
        public async Task<IActionResult> Index(string query)
        {
            var movies = await _context.Movies.ToListAsync();
            var ratings = await _context.Ratings.ToListAsync();
            if (string.IsNullOrEmpty(query))
            {
                return View(new SearchViewModel { Movies = movies.Select(m => new MovieViewModel(m)).ToList() });
            }
            var trainingFeatures = PrepareTrainingFeatures(movies, ratings);
            var model = _rankingService.TrainPairwise(trainingFeatures);
            var inferenceFeatures = PrepareInferenceFeatures(movies, ratings, query);
            var rankings = _rankingService.GetRankings(model, inferenceFeatures);
            float maxScore = rankings.Any() ? rankings.Max(r => r.Score) : 1;
            float minScore = rankings.Any() ? rankings.Min(r => r.Score) : 0;
            float range = maxScore - minScore;
            if (range == 0) range = 1;
            var rankedMovies = rankings.Join(movies, 
                r => r.MovieId, 
                m => m.Id, 
                (r, m) => new MovieViewModel(m) { Score = ((r.Score - minScore) / range) * 10.0f })
                .OrderByDescending(m => m.Score)
                .ToList();
            return View(new SearchViewModel { Query = query, Movies = rankedMovies });
        }
        public async Task<IActionResult> Comparison()
        {
            var movies = await _context.Movies.ToListAsync();
            var ratings = await _context.Ratings.ToListAsync();
            var trainingFeatures = PrepareTrainingFeatures(movies, ratings);
            var actionInference = PrepareInferenceFeatures(movies, ratings, "action");
            var baseline = movies.OrderByDescending(m => m.AvgRating).ToList();
            var pointwiseModel = _rankingService.TrainPointwise(trainingFeatures);
            var pointwiseRankings = _rankingService.GetRankings(pointwiseModel, actionInference);
            var pointwiseMetrics = _rankingService.CalculateMetrics(actionInference, pointwiseRankings);
            var pairwiseModel = _rankingService.TrainPairwise(trainingFeatures);
            var pairwiseRankings = _rankingService.GetRankings(pairwiseModel, actionInference);
            var pairwiseMetrics = _rankingService.CalculateMetrics(actionInference, pairwiseRankings);
            var listwiseModel = _rankingService.TrainListwise(trainingFeatures);
            var listwiseRankings = _rankingService.GetRankings(listwiseModel, actionInference);
            var listwiseMetrics = _rankingService.CalculateMetrics(actionInference, listwiseRankings);
            var model = new ComparisonViewModel
            {
                Baseline = baseline.Select(m => new MovieViewModel(m)).ToList(),
                Pointwise = pointwiseRankings.Join(movies, r => r.MovieId, m => m.Id, (r, m) => new MovieViewModel(m) { Score = r.Score }).ToList(),
                Pairwise = pairwiseRankings.Join(movies, r => r.MovieId, m => m.Id, (r, m) => new MovieViewModel(m) { Score = r.Score }).ToList(),
                Listwise = listwiseRankings.Join(movies, r => r.MovieId, m => m.Id, (r, m) => new MovieViewModel(m) { Score = r.Score }).ToList(),
                PointwiseMetrics = pointwiseMetrics,
                PairwiseMetrics = pairwiseMetrics,
                ListwiseMetrics = listwiseMetrics
            };
            return View(model);
        }
        private List<MovieFeatures> PrepareTrainingFeatures(List<Movie> movies, List<Rating> ratings)
        {
            var features = new List<MovieFeatures>();
            var queries = new[] { "action", "romantic", "drama" };
            uint groupId = 1;
            foreach (var q in queries)
            {
                features.AddRange(PrepareInferenceFeatures(movies, ratings, q, groupId++));
            }
            return features;
        }
        private List<MovieFeatures> PrepareInferenceFeatures(List<Movie> movies, List<Rating> ratings, string query, uint groupId = 1)
        {
            return movies.Select(m => new MovieFeatures
            {
                MovieId = m.Id,
                GroupId = groupId,
                Label = CalculateRelevance(m.Id, ratings, query, m.Genre),
                GenreMatch = m.Genre.Contains(query, StringComparison.OrdinalIgnoreCase) ? 1.0f : 0.0f,
                AvgRating = (float)m.AvgRating,
                Popularity = (float)m.RatingCount / 200.0f
            }).ToList();
        }
        private float CalculateRelevance(int movieId, List<Rating> ratings, string query, string movieGenre)
        {
            bool isGenreMatch = movieGenre.Contains(query, StringComparison.OrdinalIgnoreCase);
            if (!isGenreMatch) return 1.0f; 
            var movieRatings = ratings.Where(r => r.MovieId == movieId).ToList();
            if (!movieRatings.Any()) return 2.0f; 
            float avg = (float)movieRatings.Average(r => r.Value);
            if (avg >= 4.0f) return 3.0f; 
            return 2.0f; 
        }
        public IActionResult Privacy()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
    public class SearchViewModel
    {
        public string Query { get; set; } = string.Empty;
        public List<MovieViewModel> Movies { get; set; } = new();
    }
    public class ComparisonViewModel
    {
        public List<MovieViewModel> Baseline { get; set; } = new();
        public List<MovieViewModel> Pointwise { get; set; } = new();
        public List<MovieViewModel> Pairwise { get; set; } = new();
        public List<MovieViewModel> Listwise { get; set; } = new();
        public RankingMetrics PointwiseMetrics { get; set; } = new();
        public RankingMetrics PairwiseMetrics { get; set; } = new();
        public RankingMetrics ListwiseMetrics { get; set; } = new();
    }
    public class MovieViewModel
    {
        public MovieViewModel(Movie m)
        {
            Id = m.Id;
            Title = m.Title;
            Genre = m.Genre;
            AvgRating = m.AvgRating;
            RatingCount = m.RatingCount;
        }
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public double AvgRating { get; set; }
        public int RatingCount { get; set; }
        public float Score { get; set; }
    }
}

