using System.ComponentModel.DataAnnotations;
namespace MovieRankingSystem.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public double AvgRating { get; set; }
        public int RatingCount { get; set; }
    }
}


